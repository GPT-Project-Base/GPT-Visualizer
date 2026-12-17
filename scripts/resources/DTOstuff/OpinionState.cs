using Godot;
using System;

[GlobalClass]
public partial class OpinionState : Resource
{
	public uint AgentID;
	public uint OpinionID;
	public float Value;
	public float Confidence;
	public uint FrameID;
}
