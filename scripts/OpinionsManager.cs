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
	
	
}
