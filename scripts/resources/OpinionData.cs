using Godot;
using System;

[GlobalClass]
public partial class OpinionData : Resource
{
	[Export] public string Name = "";
	[Export] public float Value;        //range -1,1
	[Export] public float Strength;     //range 0,1
}
