using Godot;
using System;
using System.Collections.Generic;
using System.Text.Json;

public partial class LoadManagerV : Node
{
	[Export] private GridContainer gridContainer;
	[Export] private PackedScene locationScene;

	// These paths use the example files in the repository.
	[Export] private string locationStatesPath = "user://location_states.json";
	[Export] private string opinionStatesPath = "user://opinion_states.json";

	public bool LoadFrame(int frame)
	{
		try
		{
			var locations = new Dictionary<int, LocationData>();
			var people = new Dictionary<int, PersonData>();
			var opinionNames = new Dictionary<uint, string>();

			// Copy the initial data rather than modifying SavedLocations.
			foreach (LocationData source in OpinionsManager.Instance.SavedLocations)
			{
				locations.Add(source.Id, new LocationData
				{
					Id = source.Id,
					LocationName = source.LocationName
				});

				foreach (PersonData person in source.People)
				{
					people.Add(person.GlobalID, new PersonData
					{
						Id = person.Id,
						GlobalID = person.GlobalID,
						Name = person.Name,
						InteractChance = person.InteractChance,
						InfluenceChance = person.InfluenceChance
					});
				}
			}

			foreach (OpinionData opinion in OpinionsManager.Instance.SavedOpinions)
				opinionNames.Add(opinion.OpinionID, opinion.Name);

			using JsonDocument locationDocument = ReadJson(locationStatesPath);
			using JsonDocument opinionDocument = ReadJson(opinionStatesPath);

			var placedAgents = new HashSet<int>();

			foreach (JsonElement state in locationDocument.RootElement.EnumerateArray())
			{
				if (state.GetProperty("frame").GetInt32() != frame)
					continue;

				int agentId = state.GetProperty("agent_id").GetInt32();
				int locationId = state.GetProperty("location_id").GetInt32();

				if (!people.TryGetValue(agentId, out PersonData person))
					throw new InvalidOperationException($"Unknown agent {agentId}.");

				if (!locations.TryGetValue(locationId, out LocationData location))
					throw new InvalidOperationException($"Unknown location {locationId}.");

				if (!placedAgents.Add(agentId))
					throw new InvalidOperationException(
						$"Agent {agentId} has multiple locations in frame {frame}.");

				person.LocationID = locationId;
				location.People.Add(person);
			}

			if (placedAgents.Count != people.Count)
				throw new InvalidOperationException(
					$"Frame {frame} does not contain a location for every agent.");

			var seenOpinions = new HashSet<(int, uint)>();

			foreach (JsonElement state in opinionDocument.RootElement.EnumerateArray())
			{
				if (state.GetProperty("frame").GetInt32() != frame)
					continue;

				int agentId = state.GetProperty("agent_id").GetInt32();
				uint opinionId = state.GetProperty("opinion_id").GetUInt32();

				if (!people.TryGetValue(agentId, out PersonData person))
					throw new InvalidOperationException($"Unknown agent {agentId}.");

				if (!opinionNames.TryGetValue(opinionId, out string opinionName))
					throw new InvalidOperationException($"Unknown opinion {opinionId}.");

				if (!seenOpinions.Add((agentId, opinionId)))
					throw new InvalidOperationException(
						$"Duplicate opinion {opinionId} for agent {agentId} in frame {frame}.");

				person.Opinions.Add(new OpinionData
				{
					OpinionID = opinionId,
					Name = opinionName,
					Value = state.GetProperty("value").GetSingle(),
					Strength = state.GetProperty("confidence").GetSingle()
				});
			}

			foreach (PersonData person in people.Values)
			{
				if (person.Opinions.Count != opinionNames.Count)
					throw new InvalidOperationException(
						$"Frame {frame} is missing opinions for agent {person.GlobalID}.");
			}

			var views = new Dictionary<int, LocationVisualize>();

			foreach (Node child in gridContainer.GetChildren())
			{
				if (child is LocationVisualize view)
					views.Add(view.locationData.Id, view);
			}

			// Validate before changing any displayed location.
			foreach (LocationData source in OpinionsManager.Instance.SavedLocations)
			{
				if (!views.ContainsKey(source.Id))
					throw new InvalidOperationException(
						$"No location view found for location {source.Id}.");
			}

			foreach (LocationData source in OpinionsManager.Instance.SavedLocations)
				views[source.Id].ShowFrame(locations[source.Id]);

			//// Use SavedLocations order so locations stay in the same grid positions.
			//foreach (LocationData source in OpinionsManager.Instance.SavedLocations)
			//{
			//	var locationView = locationScene.Instantiate<LocationVisualize>();
			//	locationView.locationData = locations[source.Id];
			//	gridContainer.AddChild(locationView);
			//}

			return true;
		}
		catch (Exception ex) when (
			ex is JsonException ||
			ex is KeyNotFoundException ||
			ex is InvalidOperationException ||
			ex is ArgumentException ||
			ex is FormatException ||
			ex is OverflowException)
		{
			GD.PushError($"Could not load frame {frame}: {ex.Message}");
			return false;
		}
	}

	private static JsonDocument ReadJson(string path)
	{
		using var file = Godot.FileAccess.Open(path, Godot.FileAccess.ModeFlags.Read);
		if (file == null)
			throw new InvalidOperationException(
				$"Could not open {path}: {Godot.FileAccess.GetOpenError()}");

		return JsonDocument.Parse(file.GetAsText());
	}
}
