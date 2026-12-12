using Godot;
using System;

[GlobalClass]
public partial class LocationData : Resource
{
	[Export] public int Id;
	[Export] public string LocationName = "";
	[Export] public Godot.Collections.Array<PersonData> People = new();
}
