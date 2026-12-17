using Godot;
using System;

public partial class IndividualVisualize : Control
{
	public PersonData personData;
	private bool windowOpen = false;
	
	//nodes
	[Export] private Button nameButton;
	[Export] private PackedScene opinionLabel;
	[Export] private Sprite2D Icon;

	[Signal] public delegate void IndividualSelectedEventHandler(PersonData personData);
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		//setStatsToLabel();
		nameButton.Text = personData.Name;
		setIconFromOpinions();
	}
	
	private void _on_namebutton_pressed()
	{
		//statsWindow.Visible = !windowOpen;
		//windowOpen = !windowOpen;
		EmitSignal("IndividualSelected", personData);
	}

	public void setIconFromOpinions()
	{
		//get the average value of all opinions in the individual
		float averageOpinionValue = 0;
		if (personData.Opinions.Count > 0)
		{
			foreach (OpinionData opinion in personData.Opinions)
			{
				averageOpinionValue += opinion.Value;
			}
			averageOpinionValue /= personData.Opinions.Count;
		}

		//set the frame based on the average opinion value
		if (averageOpinionValue > 0.1f)
		{
			Icon.Frame = 0;
		}
		else if (averageOpinionValue < -0.1f)
		{
			Icon.Frame = 2;
		}
		else
		{
			Icon.Frame = 1;
		}
	}



}
