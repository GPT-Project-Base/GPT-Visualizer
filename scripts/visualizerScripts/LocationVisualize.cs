using Godot;
using System;

public partial class LocationVisualize : ColorRect
{
	public LocationData locationData;
	
	
	private bool windowOpen = false;
	[Export] int locationID = -1;
		
	//nodes
	[Export] private ColorRect statsWindow;
	[Export] private PackedScene individualVScene;
	[Export] private VBoxContainer peopleContainer;
	[Export] private opinionScroll scrollContainer;
	[Export] private Button nameButton;

	public override void _Ready()
	{
		//setStatsToLabel();
		nameButton.Text = locationData.LocationName;
		locationID = locationData.Id;
		scrollContainer.locationID = locationID;
		createPeople();
		scrollContainer.setStatsToLabel(locationData);
	}


	private void _on_name_button_pressed()
	{
		statsWindow.Visible = !windowOpen;
		windowOpen = !windowOpen;
	}
	
	public override void _Input(InputEvent @event){
		
		if(@event.IsActionPressed("deselect"))
		{
			//GD.Print("deselect");
			windowOpen = false;
			statsWindow.Visible = false;
			
		}
	}

	public void createPeople()
	{
		if(locationData.People.Count > 0)
		{
			foreach (PersonData individual in locationData.People)
			{
				IndividualVisualize individualV = (IndividualVisualize)individualVScene.Instantiate();
				individualV.personData = individual;
				peopleContainer.AddChild(individualV);
			}
		}
		else
		{
			GD.Print("No people found.");
		}
	}
}
