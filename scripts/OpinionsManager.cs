using Godot;
using System;

public partial class OpinionsManager : Node
{
	public static OpinionsManager Instance {get; private set;}
	
	//public static String e = "e";
	
	[Export] public Godot.Collections.Array<Opinion> OpinionList = new();

	public override void _Ready(){
		Instance = this;
	}

	//2d array of locations and individuals
	//each column is a location, each row is an individual
	[Export] public Godot.Collections.Array<Godot.Collections.Array<Individual>> PeopleInLocations = new();
	
	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("testButton"))
		{
			//print all locations and their people
			if(PeopleInLocations.Count > 0)
			{
				for (int i = 0; i < PeopleInLocations.Count; i++)
				{
					GD.Print($"Location {i}:");
					foreach (Individual individual in PeopleInLocations[i])
					{
						GD.Print($"Individual {individual.id} - {individual.name}");
					}
				}

			}
			else
			{
				GD.Print("No locations or people found.");
			}
		}	

	}
}
