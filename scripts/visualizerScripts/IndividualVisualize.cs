using Godot;
using System;

public partial class IndividualVisualize : Control
{
	public PersonData personData;
	private bool windowOpen = false;
	
	//nodes
	[Export] private ColorRect statsWindow; 
	[Export] private Button nameButton;
	[Export] private Label statsLabel;
	[Export] private PackedScene opinionLabel;
	[Export] private opinionScroll scrollContainer;

	[Signal] public delegate void IndividualSelectedEventHandler(PersonData personData);
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		//setStatsToLabel();
		nameButton.Text = personData.Name;
		scrollContainer.setStatsToLabel(personData);
	}
	
	private void _on_namebutton_pressed()
	{
		//statsWindow.Visible = !windowOpen;
		//windowOpen = !windowOpen;
		EmitSignal("IndividualSelected", personData);
	}
	
	public override void _Input(InputEvent @event){
		
		if(@event.IsActionPressed("deselect"))
		{
			windowOpen = false;
			statsWindow.Visible = false;
		}
	}
	
	
}
