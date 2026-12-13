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
}
