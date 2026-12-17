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
	[Export] private LineEdit seedInput;
	[Export] private LineEdit nameInput;
	[Export] private HBoxContainer errorLabels;
	[Export] private Label errorMessage;
	private int opinionCount = 0;

	private void _on_add_opinion_button_pressed(){
		opinionCount += 1;
		if(nameInpt.Text != "")
		{
			addOpinion(nameInpt.Text);
			nameInpt.Text = "";
		}
		else
		{
			addOpinion(opinionCount.ToString());
		}
		
	}

	public void addOpinion(string name)
	{
		foreach (OpinionData savedOpinion in OpinionsManager.Instance.SavedOpinions)
		{
			if (savedOpinion.Name == name)
			{
				GD.PushWarning($"An opinion named '{name}' already exists.");
				return;
			}
		}

		Opinion op = new Opinion(name);
		OpinionsManager.Instance.OpinionList.Add(op);

		OpinionData opD = new OpinionData
		{
			OpinionID = (uint)OpinionsManager.Instance.SavedOpinions.Count + 1,
			Name = name
		};
		OpinionsManager.Instance.SavedOpinions.Add(opD);
		updateLabel();
	}

	public void addOpinion()
	{
		addOpinion("Burger");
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
		uint numLocations = 0;
		uint numPeople = 0;
		numLocations = uint.TryParse(locationCount.Text, out numLocations) ? numLocations : 0;
		numPeople = uint.TryParse(peopleCount.Text, out numPeople) ? numPeople : 0;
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
		//send stuff to managers
		uint frameCount;
		frameCount = uint.TryParse(FrameInput.Text, out frameCount) ? frameCount : 50;
		OpinionsManager.Instance.Frames = frameCount;
		APIManager.Instance.MaxFrames = frameCount;

		uint seedValue;
		seedValue = uint.TryParse(seedInput.Text, out seedValue) ? seedValue : 0;
		APIManager.Instance.Seed = seedValue;
		
		string projectName = nameInput.Text != "" ? nameInput.Text : "Project";
		APIManager.Instance.name = projectName;

		//transition to the visualizer scene
		var visualizerScene = "res://scenes/initializationScenes/initialization.tscn";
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
