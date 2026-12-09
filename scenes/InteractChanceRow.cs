using Godot;
using System;

public partial class InteractChanceRow : HBoxContainer
{
	[Export] public Label chanceLabel;
	
	[Export] public LocationManager locationManager;
	[Export] public PeopleManager peopleManager;

	//public override void _Ready()
	//{
		////connect the slider to the function
		//chanceLabel.Text = OpinionsManager.Instance.PeopleInLocations[locationManager.selectedLocationID][peopleManager.selectedPersonID].interactChance.ToString();
	//}


	private void _on_chance_slider_value_changed(float value)
	{
		float newValue = value / 100.0F;
		chanceLabel.Text = newValue.ToString();
		OpinionsManager.Instance.PeopleInLocations[locationManager.selectedLocationID][peopleManager.selectedPersonID].interactChance = newValue;
	}
}
