using Godot;
using System;

[GlobalClass]
public partial class PersonExport : Resource
{
	public uint id;
	public string name;
	public float susceptibility = 0.5F; //influenceChance
	public float willingness; //interactChance
	public uint startingLocation;
}
