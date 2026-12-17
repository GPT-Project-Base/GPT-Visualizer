using Godot;
using System;
using System.Collections.Generic;

public partial class LocationManager : Node2D
{
	//data
	[Export] public Godot.Collections.Array<Location> Locations;
	public int totalLocations = 0;
	public int nextGlobalID = 1;

	//Assets
	[Export] public GridContainer gridContainer;
	[Export] public PackedScene locationObject;
	[Export] public Label selectedLocationLabel;
	public Location selectedLocation;
	[Export] public int selectedLocationID = -1;
	[Export] public PeopleManager peopleManager;
	[Export] public SelectedUI selectedUI;
	[Export] private LoadManager loadManager;

	public override void _EnterTree()
	{
		OpinionsManager.Instance.PeopleInLocations.Clear();
	}

	public override void _Ready()
	{
		if (OpinionsManager.Instance.LoadSavedLocations)
		{
			loadManager.InitializeSavedLocations();
		}
	}

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("deselect"))
		{
			deselect();
		}
	}
	
	public void deselect(){
		selectedLocationID = -1;
			updateUI(selectedLocationID);
	}
	
	private void updateUI(int locationID)
	{
		if(locationID == -1)//check if no location is selected
		{
			selectedLocationLabel.Text = "None";
		}
		else
		{
			selectedLocation = Locations[locationID];
			selectedLocationLabel.Text = "Location " + selectedLocation.LocationID;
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

	public void AddLocation()
	{
		if (OpinionsManager.Instance.PeopleInLocations.Count != Locations.Count)
		{
			throw new InvalidOperationException(
				$"Location state is out of sync: {Locations.Count} locations, " +
				$"{OpinionsManager.Instance.PeopleInLocations.Count} population entries.");
		}

		Location location = new Location();
		
		if (locationObject != null)
		{
			Location locationInstance = locationObject.Instantiate<Location>();
			locationInstance.LocationID = Locations.Count+1;
			locationInstance.PersonAdded += OnPersonAdded;
			Locations.Add(locationInstance);
			gridContainer.AddChild(locationInstance);
			if(selectedLocationID == -1){
				selectedLocationID = Locations.Count - 1;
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
		if (selectedLocationID != -1 && locationID == selectedLocation.LocationID)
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
			//skip over any locations that have been removed (i.e., null entries in the Locations array)
			while(selectedLocationID >= 0 && Locations[selectedLocationID] == null)
			{
				selectedLocationID--;
			}
			updateUI(selectedLocationID);
		}
	}

	private void _on_right_button_pressed()
	{
		//select the next location in the list
		if (selectedLocationID < Locations.Count - 1)
		{
			selectedLocationID++;
			//skip over any locations that have been removed (i.e., null entries in the Locations array)
			while (selectedLocationID < totalLocations && Locations[selectedLocationID] == null)
			{ 
				selectedLocationID++;
			}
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
	
	private void _on_remove_location_button_pressed(){
		//remove the location from the list, opinionsmanager, and the gridcontainer

		if (selectedLocationID != -1 && selectedLocationID < Locations.Count)
		{
			// Remove the location from the Locations array
			Location locationToRemove = Locations[selectedLocationID];
			Locations.RemoveAt(selectedLocationID);
			// Remove the location from the grid container
			gridContainer.RemoveChild(locationToRemove);
			locationToRemove.QueueFree();
			// Remove the corresponding column from OpinionsManager.PeopleInLocations
			if (OpinionsManager.Instance.PeopleInLocations.Count > selectedLocationID)
			{
				OpinionsManager.Instance.PeopleInLocations.RemoveAt(selectedLocationID);
			}
			//decrement the LocationID of all locations after the removed location
			for (int i = selectedLocationID; i < Locations.Count; i++)
			{
				if (Locations[i] != null)
				{
					Locations[i].SetLocationId(i + 1);
				}
			}
			// Update selectedLocationID and UI
			selectedLocationID = -1;
			updateUI(selectedLocationID);
		}
	}
	public async void _on_go_button_pressed(){
		OpinionsManager.Instance.simu = true;

		//copy the peopleHere for every location to the OpinionsManager.Population array
		var savedLocations = OpinionsManager.Instance.SavedLocations;
		savedLocations.Clear();// Clear previous saved locations

		foreach (Location location in Locations)
		{
			var locationData = new LocationData
			{
				Id = location.LocationID,
				LocationName = location.LocationName
			};

			//temp implementation
			//add every other location to connectedIds list
			foreach (Location otherLocation in Locations)
			{
				if (otherLocation.LocationID != location.LocationID)
				{
					locationData.connectedIds.Add((uint)otherLocation.LocationID);
				}
			}

			foreach (Individual individual in location.PeopleHere)
			{
				var personData = new PersonData
				{
					Id = individual.id,
					GlobalID = nextGlobalID++,
					Name = individual.name,
					LocationID = location.LocationID,
					InteractChance = individual.interactChance,
					InfluenceChance = individual.influenceChance
				};

				foreach (Opinion opinion in individual.opinions)
				{
					OpinionData matchingOpinion = null;
					foreach (OpinionData savedOpinion in OpinionsManager.Instance.SavedOpinions)
					{
						if (savedOpinion.Name == opinion.getName())
						{
							matchingOpinion = savedOpinion;
							break;
						}
					}

					if (matchingOpinion == null)
						throw new InvalidOperationException(
							$"No saved opinion found for '{opinion.getName()}'.");

					personData.Opinions.Add(new OpinionData
					{
						OpinionID = matchingOpinion.OpinionID,
						Name = opinion.getName(),
						Value = opinion.value,
						Strength = opinion.strength
					});
				}
				locationData.People.Add(personData);
			}
			savedLocations.Add(locationData);
		}


		//save the savedLocations to a JSON file
		//if (!OpinionsManager.Instance.SaveLocationsToJson())
		//{
		//	GD.PushError("The locations were not saved.");
		//}


		//save the DTO to a JSON file
		APIManager.Instance.saveDataToDTO();

		string json = APIManager.Instance.ExportProjectJson("user://project.json");
		if (json == null)
			return;

		if (!await APIManager.Instance.SendProjectJson(json))
			return;

		_ = APIManager.Instance.PollEngineEvents();

		


		//transition to the visualizer scene
		transitionToScene();
	}
	
	private void transitionToScene(){
		var visualizerScene = "res://scenes/visualizerScenes/visualizer_scene.tscn";
		GetTree().ChangeSceneToFile(visualizerScene);
	}

}
