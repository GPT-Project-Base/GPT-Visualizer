using Godot;
using System;

public partial class opinionScroll : ScrollContainer
{
	[Export] public int locationID;
	[Export] PackedScene opinionLabel;
	[Export] private VBoxContainer vBox;


	public override void _Ready()
	{
		var individualVisualize = GetNodeOrNull<IndividualVisualize>("../..");

		// The location scene also uses this script, but has no individual ancestor.
		if (individualVisualize != null)
		{
			individualVisualize.IndividualSelected += handleSelectedIndividual;
		}

		createLabels();
	}

	public void handleSelectedIndividual(PersonData personData)
	{
		GD.Print("Signal recieved");
	}
	
	public void createLabels()
	{
		foreach(Opinion opinion in OpinionsManager.Instance.OpinionList)
		{
			OpinionLabel opinionLabelInstance = (OpinionLabel)opinionLabel.Instantiate();
			opinionLabelInstance.setName(opinion.Name);
			opinionLabelInstance.setValue(0);
			opinionLabelInstance.setStrength(0);
			vBox.AddChild(opinionLabelInstance);
		}
	}

	public void setStatsToLabel(PersonData personData)
	{
		//for each opinion in personData.Opinions, instantiate an opinionLabel
		//and set the name, value, and strength to the opinion's values
		if (personData!= null)
		{
			
		}
	}

	public void setStatsToLabel(LocationData locationData)
	{
		//for each opinion in OpinionsManager.Instance.OpinionList, instantiate an opinionLabel
		//set the name, average value, and average strength to the opinion label's values
		if(locationData != null)
		{
			foreach (Opinion opinion in OpinionsManager.Instance.OpinionList)
			{
				//calculate the average value and strength of the opinion for all people in the location
				float totalValue = 0;
				float totalStrength = 0;
				int count = 0;
				foreach (PersonData person in locationData.People)
				{//loop throug heach person in the location
					foreach (OpinionData personOpinion in person.Opinions)
					{// loop through each opinion in the person's opinions
						if (personOpinion.Name == opinion.Name)
						{
							totalValue += personOpinion.Value;
							totalStrength += personOpinion.Strength;
							count++;
						}
					}
				}
				float averageValue = count > 0 ? totalValue / count : 0;
				float averageStrength = count > 0 ? totalStrength / count : 0;
				//create the instance and set the averages to the albel
			}
		}
	}
}
