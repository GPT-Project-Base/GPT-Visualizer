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
		Transition();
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
		Transition();
	}

	private void Transition()
	{
		int frameCount;
		frameCount = int.TryParse(FrameInput.Text, out frameCount) ? frameCount : 50;
		OpinionsManager.Frames = frameCount;
		//transition to the visualizer scene
		var visualizerScene = "res://scenes/initializationScenes/testVisualizerScene.tscn";
		GetTree().ChangeSceneToFile(visualizerScene);
	}

}
