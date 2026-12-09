using Godot;
using System;

[GlobalClass]
public partial class Individual : Control
{
	//[Export] public int Frame;
	[Export] public int id;
	[Export] public String name;
	[Export] public Label nameLabel;
	[Export] public int locationId;
	
	[Export] public float interactChance;
	[Export] public float influenceChance;
	[Export] public Godot.Collections.Array<Opinion> opinions;//range -1,1

	//constructor
	public Individual()
	{
		id = -1;
		name = "______";
	}

	public Individual(int id, String name)
	{
		this.id = id;
		this.name = name;
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		nameLabel.Text = id + " "+ name;
		//add opinions from opinionManager into opinions array
		foreach (Opinion op in OpinionsManager.Instance.OpinionList)
		{
			opinions.Add(new Opinion(op.getName()));
		}
	}

	public void printInfo()
	{
		GD.Print($"---------\nIndividual {id} - {name} ");
		GD.Print($"Interact Chance: {interactChance}, Influence Chance: {influenceChance}");
		GD.Print($"Opinions:");
		foreach (Opinion op in opinions)
		{
			GD.Print($"Opinion: {op.getName()}, Value: {op.value}, Strength: {op.strength}");

		}
		GD.Print("---------");
	}
}
