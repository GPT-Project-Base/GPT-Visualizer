using Godot;
using System;

[GlobalClass]
public partial class PersonData : Resource
{
	[Export] public int Id;
	[Export] public string Name = "";
	[Export] public int LocationID;
	[Export] public float InteractChance; //range 0,1
	[Export] public float InfluenceChance; //range 0,1
	[Export] public Godot.Collections.Array<OpinionData> Opinions = new();
}
