using Godot;
using System;
using System.Collections.Generic;
using System.Text.Json;

public partial class OpinionsManager : Node
{
	public static OpinionsManager Instance {get; private set;}
	
	//public static String e = "e";
	
	[Export] public Godot.Collections.Array<Opinion> OpinionList = new();
	[Export] public Godot.Collections.Array<OpinionData> SavedOpinions = new();
	[Export] public Godot.Collections.Array<LocationData> SavedLocations = new();

	public override void _Ready(){
		Instance = this;
	}

	[Export]public uint Frames = 50;

	//2d array of locations and individuals
	//each column is a location, each row is an individual
	[Export] public Godot.Collections.Array<Godot.Collections.Array<Individual>> PeopleInLocations = new();
	//[Export] public Godot.Collections.Array<Godot.Collections.Array<PersonData>> Population = new();
	
	public bool RandomizePopulation = false;
	public uint NumLocations = 0;
	public uint NumPeople = 0;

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

	public Godot.Collections.Array<PersonData> SavedPeople
	{
		get
		{
			var people = new Godot.Collections.Array<PersonData>();

			foreach (LocationData location in SavedLocations)
			{
				foreach (PersonData person in location.People)
					people.Add(person);
			}

			return people;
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

		//save the amount of Frames to the json file
		var framesDict = new Godot.Collections.Dictionary
		{
			["frame"] = Frames
		};

		var data = new Godot.Collections.Dictionary
		{
			["locations"] = locations,
			["frame"] = Frames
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

	public bool LoadSavedLocations = false;

	public bool LoadLocationsFromJson()
	{
		const string path = "user://saved_locations.json";
		using var file = Godot.FileAccess.Open(path, Godot.FileAccess.ModeFlags.Read);
		if(file == null)
		{
			GD.PushError($"Could not open {path}: {Godot.FileAccess.GetOpenError()}");
			return false;
		}

		var loadedLocations = new Godot.Collections.Array<LocationData>();
		var opinionNames = new HashSet<string>();

		try
		{
			using JsonDocument document = JsonDocument.Parse(file.GetAsText());
			JsonElement locations = document.RootElement.GetProperty("locations");

			foreach(JsonElement locationJson in locations.EnumerateArray())
			{
				var location = new LocationData
				{//creating new locationData from the json data
					Id = locationJson.GetProperty("id").GetInt32(),
					LocationName = locationJson.GetProperty("locationName").GetString()
						?? throw new JsonException("Missing 'locationName' property")
				};

				//for editor
				if(location.Id != loadedLocations.Count)
				{
					throw new JsonException(
						"Location IDs must start at 0 and match their order in the file.");
				}
				//creating personData for each person in the location
				foreach (JsonElement personJson in locationJson.GetProperty("people").EnumerateArray())
				{
					var person = new PersonData
					{//creating new personData from the json data
						Id = personJson.GetProperty("id").GetInt32(),
						Name = personJson.GetProperty("name").GetString()
							?? throw new JsonException("Missing 'name' property"),
						LocationID = personJson.GetProperty("locationId").GetInt32(),
						InteractChance = personJson.GetProperty("interactChance").GetSingle(),
						InfluenceChance = personJson.GetProperty("influenceChance").GetSingle()
					};
					
					if(person.LocationID != location.Id)
					{
						throw new JsonException(
							"Person's LocationID must match the LocationData's ID.");
					}

					foreach (JsonElement opinionJson in personJson.GetProperty("opinions").EnumerateArray())
					{
						var opinion = new OpinionData
						{//creating new opinionData from the json data
							Name = opinionJson.GetProperty("name").GetString()
								?? throw new JsonException("Missing 'name' property"),
							Value = opinionJson.GetProperty("value").GetSingle(),
							Strength = opinionJson.GetProperty("strength").GetSingle()
						};
						//add the opinion to the person's opinions list
						//and add the opinion name to the opinionNames set
						person.Opinions.Add(opinion);
						opinionNames.Add(opinion.Name);
					}
					//add the person to the location's people list
					location.People.Add(person);
				}
				//add the location to the loadedLocations list
				loadedLocations.Add(location);
			}
		}

		catch (Exception ex) when(
			ex is JsonException || 
			ex is KeyNotFoundException || 
			ex is InvalidOperationException || 
			ex is FormatException || 
			ex is OverflowException)
		{
			GD.PushError($"Error parsing {path}: {ex.Message}");
			return false;
		}

		//replace current saved locations with loaded locations
		SavedLocations.Clear();
		SavedLocations = loadedLocations;

		//reset the OpinionList and add new opinions based on the loaded locations
		foreach (Opinion opinion in OpinionList)
		{
			opinion.Free();
		}
		OpinionList.Clear();

		foreach (string opinionName in opinionNames)
		{
			OpinionList.Add(new Opinion(opinionName));
		}

		PeopleInLocations.Clear();
		RandomizePopulation = false;
		simu = false;
		LoadSavedLocations = true;

		GD.Print($"Loaded locations from {ProjectSettings.GlobalizePath(path)}");

		return true;

	}

}
