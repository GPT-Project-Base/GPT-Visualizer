using Godot;
using System;

[GlobalClass]
public partial class Individual : Control
{
	//[Export] public int Frame;
	[Export] public int id;
	[Export] public String name;
	[Export] public int locationId;
	[Export] public float interactChance;
	[Export] public float influenceChance = 0.5F;
	[Export] public Godot.Collections.Array<Opinion> opinions;//range -1,1


	[Export] public Label nameLabel;
	//[Export] public Sprite2D Icon;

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
			GD.Print($"{op.getName()}, Value: {op.value}, Strength: {op.strength}");
		}
		GD.Print("---------");
	}
	
	//public void setIconFromOpinions()
	//{
	//	//get the average value of all opinions in the individual
	//	float averageOpinionValue = 0;
	//	if (opinions.Count > 0)
	//	{
	//		foreach (Opinion opinion in opinions)
	//		{
	//			averageOpinionValue += opinion.value;
	//		}
	//		averageOpinionValue /= opinions.Count;
	//	}

	//	//set the frame based on the average opinion value
	//	if (averageOpinionValue > 0.5f)
	//	{
	//		Icon.Frame = 0;
	//	}
	//	else if (averageOpinionValue < -0.5f)
	//	{
	//		Icon.Frame = 2;
	//	}
	//	else
	//	{
	//		Icon.Frame = 1;
	//	}
	//}
}
