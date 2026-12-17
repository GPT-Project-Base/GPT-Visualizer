using Godot;
using System;

[GlobalClass]
public partial class LocationData : Resource
{
	[Export] public int Id;
	[Export] public string LocationName = "";
	[Export] public Godot.Collections.Array<PersonData> People = new();
	[Export] public Godot.Collections.Array<uint> connectedIds = new(); //Id of connected locations
}
