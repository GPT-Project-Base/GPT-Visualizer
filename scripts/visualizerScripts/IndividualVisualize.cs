using Godot;
using System;

public partial class IndividualVisualize : Control
{
	public PersonData personData;
	private bool windowOpen = false;
	
	//nodes
	[Export] private Button nameButton;
	[Export] private PackedScene opinionLabel;

	[Signal] public delegate void IndividualSelectedEventHandler(PersonData personData);
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		//setStatsToLabel();
		nameButton.Text = personData.Name;
	}
	
	private void _on_namebutton_pressed()
	{
		//statsWindow.Visible = !windowOpen;
		//windowOpen = !windowOpen;
		EmitSignal("IndividualSelected", personData);
	}
	
	
	
}
