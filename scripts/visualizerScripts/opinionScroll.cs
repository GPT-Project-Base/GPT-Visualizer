using Godot;
using System;

public partial class opinionScroll : ScrollContainer
{
	[Export] public int locationID;
	[Export] PackedScene opinionLabel;
	[Export] private VBoxContainer vBox;
	[Export] public LocationData locationData;
	[Export] private Label topLabel;


	public override void _Ready()
	{
		//createLabels();
	}

	public void handleSelectedIndividual(PersonData personData)
	{
		//GD.Print("Signal recieved");
		topLabel.Text = ($"{personData.Name} Stats\nOpinions:");
		//access each opinionLabel in the vBox and set the name, value, and strength to the opinion's values
		foreach (Node child in vBox.GetChildren())
		{
			if (child is OpinionLabel opinionLabel)
			{
				foreach (OpinionData opinion in personData.Opinions)
				{
					if (opinionLabel.getName() == opinion.Name)
					{
						opinionLabel.setValue(opinion.Value);
						opinionLabel.setStrength(opinion.Strength);
					}
				}
			}
		}
	}

	public void createLabels(PersonData personData)
	{
		//get the opinions from a person inside of the locationData.People list and create an opinionLabel for each opinion
		foreach (OpinionData opinion in personData.Opinions)
		{
			OpinionLabel opinionLabelInstance = (OpinionLabel)opinionLabel.Instantiate();
			vBox.AddChild(opinionLabelInstance);
			opinionLabelInstance.setName(opinion.Name);
			opinionLabelInstance.setValue(0);
			opinionLabelInstance.setStrength(0);
		}
		
	}

    public void ClearLabels()
    {
        foreach (Node child in vBox.GetChildren())
        {
            if (child is OpinionLabel)
            {
                vBox.RemoveChild(child);
                child.QueueFree();
            }
        }

        topLabel.Text = "Average\nOpinions:";
    }

    public void _on_name_button_pressed()
	{
		//for each opinion in OpinionsManager.Instance.OpinionList, instantiate an opinionLabel
		//set the name, average value, and average strength to the opinion label's values
		topLabel.Text = ($"Average\nOpinions:");
		if (locationData.People.Count > 0)
		{
			var samplePerson = locationData.People[0];
			foreach (OpinionData opinion in samplePerson.Opinions)
			{
				//calculate the average value and strength of the opinion for all people in the location
				float totalValue = 0;
				float totalStrength = 0;
				int count = 0;
				foreach (PersonData person in locationData.People)
				{//loop through each person in the location
					foreach (OpinionData personOpinion in person.Opinions)
					{// loop through each opinion in the person's opinions
						if (personOpinion.Name == opinion.Name)
						{
							totalValue += personOpinion.Value;
							totalStrength += personOpinion.Strength;
							count++;
						}
					}
				}//calculate the average value and strength of the opinion for all people in the location
				float averageValue = count > 0 ? totalValue / count : 0;
				float averageStrength = count > 0 ? totalStrength / count : 0;
				foreach (Node child in vBox.GetChildren())
				{
					if (child is OpinionLabel opinionLabel)
					{//loop through each opinionLabel and set the stats to the
					 //average value and strength of the opinion for all people in the location
						foreach (OpinionData selectedOpinion in samplePerson.Opinions)
						{
							if (opinionLabel.getName() == selectedOpinion.Name)
							{
								opinionLabel.setValue(averageValue);
								opinionLabel.setStrength(averageStrength);
							}
						}
					}
				}
			}
		}
	}
}
