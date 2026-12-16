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
	
	private void _on_back_button_pressed(){
		OpinionsManager.Instance.RandomizePopulation = false;
		transitionToScene();
	}
	private void transitionToScene(){
		var SceneDestination = "res://scenes/initializationScenes/testVisualizerScene.tscn";
		GetTree().ChangeSceneToFile(SceneDestination);
	}
	
}
