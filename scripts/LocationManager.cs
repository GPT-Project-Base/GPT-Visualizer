using Godot;
using System;
using System.Collections.Generic;

public partial class LocationManager : Node2D
{
	//data
	[Export] public Godot.Collections.Array<Location> Locations;
	
	//Assets
	[Export] public GridContainer gridContainer;
	[Export] public PackedScene locationObject;
	[Export] public Label selectedLocationLabel;
	public Location selectedLocation;
	[Export] public int selectedLocationID = -1;
	[Export] public PeopleManager peopleManager;
	[Export] public SelectedUI selectedUI;


	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("deselect"))
		{
			selectedLocationID = -1;
			updateUI(selectedLocationID);
		}
	}

	private void updateUI(int locationID)
	{
		if(locationID == -1)//check if no location is selected
		{
			selectedLocationLabel.Text = "None";
		}
		else
		{
			selectedLocationLabel.Text = "Location " + locationID;
			selectedLocation = Locations[locationID];
		}
		loopThroughLocationsAndChangecolor();
		peopleManager._on_selected_location_changed();
	}

	private void _on_add_location_pressed()
	{
		//GD.Print("added locations");
		//add a new location to the list
		AddLocation();
	}

	private void AddLocation()
	{
		Location location = new Location();
		
		if (locationObject != null)
		{
			Location locationInstance = locationObject.Instantiate<Location>();
			locationInstance.LocationID = Locations.Count;
			locationInstance.PersonAdded += OnPersonAdded;
			Locations.Add(locationInstance);
			gridContainer.AddChild(locationInstance);
			if(selectedLocationID == -1){
				selectedLocationID = locationInstance.LocationID;
				updateUI(selectedLocationID);
			}

			//add column to OpinionsManager.PeopleInLocations
			if (OpinionsManager.Instance.PeopleInLocations.Count < Locations.Count)
			{
				OpinionsManager.Instance.PeopleInLocations.Add(new Godot.Collections.Array<Individual>());
			}
			else
			{
				GD.PushWarning("PeopleInLocations already has a column for this location.");
			}

		}
		//PrintAllLocs();
		//update the UIs
		//set selectedPersonId in peopleManager to -1 to select average



	}//end of AddLocation

	private void OnPersonAdded(int locationID)
	{
		if (locationID == selectedLocationID)
		{
			detectNewPerson();
			if(peopleManager.selectedPersonID == -1)
			{
				peopleManager.UpdateUI();
			}
		}
	}

	private void detectNewPerson()
	{	
	//check if the selected location has a new person that is not in the peopleHere array
		if (selectedLocationID != -1)
		{
			foreach (Individual individual in selectedLocation.PeopleHere)
			{
				if (!peopleManager.peopleHere.Contains(individual))
				{
					peopleManager.peopleHere.Add(individual);
					//OpinionsManager.Instance.PeopleInLocations[selectedLocationID].Add(individual);
					
				}
			}
		}
	}

	private void PrintAllLocs(){
		foreach (Location loc in Locations){
			GD.Print(loc.LocationID);
		}
	}//end PrintAllLocs

	private void _on_left_button_pressed()
	{
		//select the previous location in the list
		if (selectedLocationID > 0)
		{
			selectedLocationID--;
			updateUI(selectedLocationID);
		}
	}

	private void _on_right_button_pressed()
	{
		//select the next location in the list
		if (selectedLocationID < Locations.Count - 1)
		{
			selectedLocationID++;
			updateUI(selectedLocationID);
		}
	}

	private void loopThroughLocationsAndChangecolor()
	{
		foreach (Location loc in Locations)//loop through all locations and change the color of the selected location
		{
			loc.isSelected(loc.LocationID == selectedLocationID);
		}
	}
}
