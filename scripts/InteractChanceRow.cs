using Godot;
using System;

public partial class InteractChanceRow : HBoxContainer
{
	[Export] public Label chanceLabel;
	
	[Export] public LocationManager locationManager;
	[Export] public PeopleManager peopleManager;

	private void _on_chance_slider_value_changed(float value)
	{
		float newValue = value / 100.0F;
		chanceLabel.Text = newValue.ToString("F3");
		OpinionsManager.Instance.PeopleInLocations[locationManager.selectedLocationID][peopleManager.selectedPersonID].interactChance = newValue;
	}
	
	public void setTextToValue(float value){
		chanceLabel.Text = value.ToString("F3");
	}
}
