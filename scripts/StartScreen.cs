using Godot;
using System;

public partial class StartScreen : Node2D
{
	
	public override void _Ready(){
		//GD.Print(OpinionsManager.e);
	}
	
	[Export] private LineEdit nameInpt;
	[Export] private Label ListLabel;
	[Export] private LineEdit locationCount;
	[Export] private LineEdit peopleCount;
	[Export] private LineEdit FrameInput;
	[Export] private HBoxContainer errorLabels;
	[Export] private Label errorMessage;
	private int opinionCount = 0;

	private void _on_add_opinion_button_pressed(){
		
		if(nameInpt.Text != "")
		{
			addOpinion(nameInpt.Text);
			nameInpt.Text = "";
		}
		else
		{
			addOpinion(opinionCount.ToString());
		}
		opinionCount += 1;
	}
	
	public void addOpinion(String name){
		//GD.Print(name);
		Opinion op = new Opinion(name);
		OpinionsManager.Instance.OpinionList.Add(op);
		updateLabel();
	}

	public void addOpinion()
	{
		GD.Print("default");
		Opinion op = new Opinion();
		OpinionsManager.Instance.OpinionList.Add(op);
		updateLabel();
	}

	private void printOpinions()
	{
		GD.Print("All Opinions:");
		foreach (Opinion op in OpinionsManager.Instance.OpinionList)
		{
			GD.Print(op.getName());
		}
		GD.Print("\n");
	}

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("testButton"))
		{
			printOpinions();
		}
	}
	
	private void updateLabel(){
		string labelText = "Opinions:\n";
		foreach (Opinion op in OpinionsManager.Instance.OpinionList)
		{
			labelText += op.getName() + "\n";
		}
		ListLabel.Text = labelText;
	}

	private void _on_go_to_button_pressed(){
		//go to visualizer scene
		if (OpinionsManager.Instance.OpinionList.Count > 0)
		{//only transition if there is at least one opinion
			TransitionToNew();
		}else{
			errorLabels.Visible = true;
			errorMessage.Text = "No opinions being tracked";
		}
	}
	
	private void _on_random_initialize_button_pressed(){


		OpinionsManager.Instance.RandomizePopulation = true;

		//get the number of locations and people from the input fields
		int numLocations = 0;
		int numPeople = 0;
		numLocations = int.TryParse(locationCount.Text, out numLocations) ? numLocations : 0;
		numPeople = int.TryParse(peopleCount.Text, out numPeople) ? numPeople : 0;
		OpinionsManager.Instance.NumLocations = numLocations;
		OpinionsManager.Instance.NumPeople = numPeople;
		if (numLocations > 0 && numPeople > 0 && OpinionsManager.Instance.OpinionList.Count > 0)
		{//only transition if the inputs are valid & there is at least one opinion
			TransitionToNew();
		}else{
			errorLabels.Visible = true;
			errorMessage.Text = "No opinions being tracked \nor Invalid Location or People amount";
		}
	}

	private void TransitionToNew()
	{
		int frameCount;
		frameCount = int.TryParse(FrameInput.Text, out frameCount) ? frameCount : 50;
		OpinionsManager.Instance.Frames = frameCount;
		//transition to the visualizer scene
		var visualizerScene = "res://scenes/initializationScenes/testVisualizerScene.tscn";
		GetTree().ChangeSceneToFile(visualizerScene);
	}
	
	private void _on_go_from_saved_pressed(){
		if (OpinionsManager.Instance.LoadLocationsFromJson())
		{
			TransitionToNew();
		}
		else
		{
			errorLabels.Visible = true;
			errorMessage.Text = "No saved locations found";
		}
	}
	

}
