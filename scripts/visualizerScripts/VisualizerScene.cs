using Godot;
using System;

public partial class VisualizerScene : Node2D
{
	
	//nodes
	[Export] private GridContainer gridContainer;
	[Export] private PackedScene locationV; 
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		createLocations();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
	public void createLocations(){
		//create a location with the location data
		//from the OpinionsManager.Instance.SavedLocations
		foreach (LocationData location in OpinionsManager.Instance.SavedLocations)
		{
			var locationVInstance = locationV.Instantiate<LocationVisualize>();
			locationVInstance.locationData = location;
			gridContainer.AddChild(locationVInstance);
		}

	}
	
}
