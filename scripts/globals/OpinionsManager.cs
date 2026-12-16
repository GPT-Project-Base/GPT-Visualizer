using Godot;
using System;

public partial class OpinionsManager : Node
{
	public static OpinionsManager Instance {get; private set;}
	
	//public static String e = "e";
	
	[Export] public Godot.Collections.Array<Opinion> OpinionList = new();
	[Export] public Godot.Collections.Array<LocationData> SavedLocations = new();

	public override void _Ready(){
		Instance = this;
	}

	[Export]public int Frames = 50;

	//2d array of locations and individuals
	//each column is a location, each row is an individual
	[Export] public Godot.Collections.Array<Godot.Collections.Array<Individual>> PeopleInLocations = new();
	//[Export] public Godot.Collections.Array<Godot.Collections.Array<PersonData>> Population = new();
	
	public bool RandomizePopulation = false;
	public int NumLocations = 0;
	public int NumPeople = 0;

	public bool simu = false;
	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("testButton"))
		{
			//print all locations and their people
			if(!simu)
			{
				GD.Print("initializing Simulation");
				if(PeopleInLocations.Count > 0)
				{
					for (int i = 0; i < PeopleInLocations.Count; i++)
					{
						//GD.Print($"__________\nLocation {i}:");
						foreach (Individual individual in PeopleInLocations[i])
						{
							GD.Print($"Individual {individual.id} - {individual.name}\n\tLocation:{individual.locationId} \n\tInteractChance: {individual.interactChance}");
							foreach (Opinion opinion in individual.opinions)
							{
								GD.Print($"\t\tOpinion: {opinion.getName()}, Value: {opinion.value}, Strength: {opinion.strength}");
							}
						}
					}
				}
				else
				{
					GD.Print("No people found.");
				}
				GD.Print("\n---------------\n");
			}
			else
			{
				//print all saved locations and their people
				GD.Print("In Simulation");
				if(SavedLocations.Count > 0)
				{
					for (int i = 0; i < SavedLocations.Count; i++)
					{
						GD.Print($"__________\nLocation {i}: {SavedLocations[i].LocationName}");
						foreach (PersonData person in SavedLocations[i].People)
						{
							GD.Print($"Individual {person.Id} - {person.Name}\n\tLocation:{person.LocationID} \n\tInteractChance: {person.InteractChance}");
							foreach (OpinionData opinion in person.Opinions)
							{
								GD.Print($"\t\tOpinion: {opinion.Name}, Value: {opinion.Value}, Strength: {opinion.Strength}");
							}
						}
					}
				}
				else
				{
					GD.Print("No saved locations found.");
				}
				GD.Print("\n---------------\n");
			}
		}

	}

	public bool SaveLocationsToJson()
	{
		var locations = new Godot.Collections.Array();

		foreach (LocationData location in SavedLocations)
		{
			var people = new Godot.Collections.Array();

			foreach (PersonData person in location.People)
			{
				var opinions = new Godot.Collections.Array();

				foreach (OpinionData opinion in person.Opinions)
				{
					opinions.Add(new Godot.Collections.Dictionary
					{
						["name"] = opinion.Name,
						["value"] = opinion.Value,
						["strength"] = opinion.Strength
					});
				}

				people.Add(new Godot.Collections.Dictionary
				{
					["id"] = person.Id,
					["name"] = person.Name,
					["locationId"] = person.LocationID,
					["interactChance"] = person.InteractChance,
					["influenceChance"] = person.InfluenceChance,
					["opinions"] = opinions
				});
			}

			locations.Add(new Godot.Collections.Dictionary
			{
				["id"] = location.Id,
				["locationName"] = location.LocationName,
				["people"] = people
			});
		}

		var data = new Godot.Collections.Dictionary
		{
			["locations"] = locations
		};

		string json = Json.Stringify(data, "\t");
		const string path = "user://saved_locations.json";

		using var file = Godot.FileAccess.Open(path, Godot.FileAccess.ModeFlags.Write);
		if (file == null)
		{
			GD.PushError($"Could not open {path}: {Godot.FileAccess.GetOpenError()}");
			return false;
		}

		file.StoreString(json);
		file.Flush();

		if (file.GetError() != Error.Ok)
		{
			GD.PushError($"Could not write {path}: {file.GetError()}");
			return false;
		}

		GD.Print($"Saved locations to {ProjectSettings.GlobalizePath(path)}");
		return true;
	}

}
