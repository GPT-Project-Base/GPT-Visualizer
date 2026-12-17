using Godot;
using System;

[GlobalClass]
public partial class LocationExport : Resource
{
	public uint id;
	public Godot.Collections.Array<uint> LinkedLocs;
}
