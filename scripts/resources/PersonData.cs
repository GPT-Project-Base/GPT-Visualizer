using Godot;
using System;

[GlobalClass]
public partial class PersonData : Resource
{
	[Export] public int Id;
	[Export] public int GlobalID;
	[Export] public string Name = "";
	[Export] public int LocationID;
	[Export] public float InteractChance; //range 0,1
	[Export] public float InfluenceChance = 0.5F; //range 0,1
	[Export] public Godot.Collections.Array<OpinionData> Opinions = new();
}
