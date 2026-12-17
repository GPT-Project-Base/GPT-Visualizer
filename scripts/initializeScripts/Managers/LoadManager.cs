using Godot;
using System;

public partial class LoadManager : Node
{

	[Export] private LocationManager locationManager;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		
	}

	public void InitializeSavedLocations()
	{
		if (locationManager == null)
		{
			GD.PushError("LocationManager is null");
			return;
		}

		foreach (LocationData savedLocation in OpinionsManager.Instance.SavedLocations)
		{
			locationManager.AddLocation();

			Location location = locationManager.Locations[locationManager.Locations.Count - 1];
			location.LocationName = savedLocation.LocationName;

			if (savedLocation.LocationName.EndsWith("Home"))
			{
				location.typeDropdown.Select(0); // Select "Home" option
			}
			else if (savedLocation.LocationName.EndsWith("Office"))
			{
				location.typeDropdown.Select(1); // Select "Office" option
			}
			else if (savedLocation.LocationName.EndsWith("Restaurant"))
			{
				location.typeDropdown.Select(2); // Select "Restaurant" option
			}
			else
			{
				GD.PushWarning($"Unknown location type for {savedLocation.LocationName}");
			}

			foreach( PersonData savedPerson in savedLocation.People)
			{ 
				if(location.individualObject == null)
				{
					GD.PushError("Individual object is null");
					return;
				}

				// Add the individual to the location
				location.AddIndividual(savedPerson.Name);
				Individual individual = location.PeopleHere[location.PeopleHere.Count - 1];

				// Set the individual's properties based on the saved data
				individual.id = savedPerson.Id;
                individual.locationId = location.LocationID;
                individual.name = savedPerson.Name;
				individual.interactChance = savedPerson.InteractChance;
				individual.influenceChance = savedPerson.InfluenceChance;
				individual.nameLabel.Text = individual.id + " " + savedPerson.Name;

				//remove any default opinions that were added when the individual was created
				foreach (Opinion opinion in individual.opinions)
				{
					opinion.Free();
				}
				individual.opinions.Clear();

				foreach(OpinionData savedOpinion in savedPerson.Opinions)
				{
					individual.opinions.Add(new Opinion(savedOpinion.Name)
					{
						value = savedOpinion.Value,
						strength = savedOpinion.Strength
					});
				}
			}
		}

		locationManager.deselect();
		OpinionsManager.Instance.LoadSavedLocations = false;
		GD.Print("Saved locations loaded successfully");
	}

}
