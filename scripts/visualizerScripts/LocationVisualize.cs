using Godot;
using System;

public partial class LocationVisualize : Control
{
	[Export] public LocationData locationData;
	
	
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
		scrollContainer.locationData = locationData;
		createPeople();
		if(locationData.People.Count > 0)
		{
			scrollContainer.createLabels(locationData.People[0]);
			scrollContainer._on_name_button_pressed();
		}
		else
		{
			GD.Print("No people found in location: " + locationData.LocationName);
		}
		//scrollContainer.setStatsToLabel(locationData);
	}


	public void createPeople()
	{
		if(locationData.People.Count > 0)
		{
			foreach (PersonData individual in locationData.People)
			{
				IndividualVisualize individualV = (IndividualVisualize)individualVScene.Instantiate();
				individualV.personData = individual;
				individualV.IndividualSelected += scrollContainer.handleSelectedIndividual;
				peopleContainer.AddChild(individualV);
			}
			
		}
		else
		{
			GD.Print("No people found.");
		}
	}

	public void ShowFrame(LocationData newData)
	{
		foreach (Node child in peopleContainer.GetChildren())
		{
			if (child is IndividualVisualize)
			{
				peopleContainer.RemoveChild(child);
				child.QueueFree();
			}
		}

		locationData = newData;
		scrollContainer.locationData = newData;
		scrollContainer.ClearLabels();

		createPeople();

		if (newData.People.Count > 0)
		{
			scrollContainer.createLabels(newData.People[0]);
			scrollContainer._on_name_button_pressed();
		}
	}
}
