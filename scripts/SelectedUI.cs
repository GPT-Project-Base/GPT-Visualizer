using Godot;
using System;

public partial class SelectedUI : Node
{

	[Export] public Container locationScroll;
	[Export] public VBoxContainer LocationUI;
	[Export] public Container peopleScroll;
	[Export] public VBoxContainer PersonUI;
	[Export] private HSlider interactChanceSlider;
	
	[Export] public LocationManager locationManager;
	[Export] public PeopleManager peopleManager;

	[Export] private PackedScene uiRowScene;
	[Export] private PackedScene averageRowScene;

	//[Export]public Godot.Collections.Array<UiRow> uiRows;

	public override void _Ready()
	{
		//locationManager = GetNode<LocationManager>("/root/LocationManager");
		GD.Print(locationManager.selectedLocationID);

		//attach UI rows for everey opinion in OpinionsManager.Instance.OpinionList
		foreach (Opinion op in OpinionsManager.Instance.OpinionList)
		{
			//create a new UiRow for each opinion
			var row = uiRowScene.Instantiate<UiRow>();
			//add it to person UI
			PersonUI.AddChild(row);
			//set the opinion for the row
			row.setOpinion(op);
			//$VBoxContainer/HBoxContainer/valueSlider
			//$VBoxContainer/HBoxContainer2/strengthSldier
			var valSlider = row.GetNode<HSlider>("VBoxContainer/HBoxContainer/valueSlider");
			var strSlider = row.GetNode<HSlider>("VBoxContainer/HBoxContainer2/strengthSldier");            
			//GD.Print(slider.Value);
			valSlider.ValueChanged += sliderValue => UpdateSelectedOpinion(op, sliderValue);
			strSlider.ValueChanged += sliderValue => UpdateSelectedStrength(op, sliderValue);

			//add an averageRow to locationUI for each opinion
			var averageRow = averageRowScene.Instantiate<AverageRow>();
			LocationUI.AddChild(averageRow);
			averageRow.setOpinion(op);
			


		}

	}

	private void UpdateSelectedStrength(Opinion template, double sliderValue)
	{
		int selected = peopleManager.selectedPersonID;
		if (selected < 0 || selected >= peopleManager.peopleHere.Count)
		{
			GD.PushWarning("Cannot update strength: no valid person is selected.");
			return;
		}
		Individual person = peopleManager.peopleHere[selected];
		foreach (Opinion opinion in person.opinions)
		{
			if (opinion.getName() == template.getName())
			{
				opinion.strength = (float)(sliderValue / 100.0);
				return;
			}
		}
	}

	//update the opinion value in the selected individual
	private void UpdateSelectedOpinion(Opinion template, double sliderValue)
	{
		//GD.Print($"Updating opinion '{template.getName()}' to value {sliderValue} for selected individual.");
		int selected = peopleManager.selectedPersonID;
		if (selected < 0 || selected >= peopleManager.peopleHere.Count)
		{
			GD.PushWarning("Cannot update opinion: no valid person is selected.");
			return;
		}
		Individual person = peopleManager.peopleHere[selected];
		//GD.Print($"Updating opinion '{template.getName()}' to value {sliderValue} for selected individual '{person.name}'.");
		//set interact chance of person to the value of the interactChanceSlider
		person.interactChance = (float)(interactChanceSlider.Value / 100.0);
		foreach (Opinion opinion in person.opinions)
		{
			if (opinion.getName() == template.getName())
			{
				opinion.value = (float)(sliderValue / 100.0);
				return;
			}
		}

		// Create a separate opinion for this person if they don't have one yet.
		//var newOpinion = new Opinion(template.getName());
		//newOpinion.value = (float)(sliderValue / 100.0);
		//person.opinions.Add(newOpinion);
	}

	//switch between location and person UI

	public void _on_people_manager_selected_person_changed(int selected)
	{
		//set loccation ui if no individual is selected, person ui otherwise
		if (selected == -1)//display average stats for location
		{
			locationScroll.Visible = true;
			LocationUI.Visible = true;
			peopleScroll.Visible = false;
			PersonUI.Visible = false;

			//for each label in locationUI, set the text to the average opinion value
			//for that opinion across all people in the selected location
			foreach(Node child in LocationUI.GetChildren())
			{
				if(child is not AverageRow row)//skip if not a AverageRow
					continue;

				foreach (Opinion opinion in OpinionsManager.Instance.OpinionList)
				{
					if (opinion.getName() == row.opinion.getName())
					{
						//calculate average value of this opinion across all people in the selected location
						float totalValue = 0;
						float totalStrength = 0;
						int count = 0;
						if(locationManager.selectedLocationID != -1 && locationManager.selectedLocation != null)
						{
							foreach (Individual individual in locationManager.selectedLocation.PeopleHere)
							{
								foreach (Opinion individualOpinion in individual.opinions)
								{
									if (individualOpinion.getName() == opinion.getName())
									{
										totalValue += individualOpinion.value;
										totalStrength += individualOpinion.strength;
										count++;
									}
								}
							}
						}
						float averageValue = count > 0 ? totalValue / count : 0;
						float averageStrength = count > 0 ? totalStrength / count : 0;
						row.SetDisplayedValue(averageValue);
						row.SetDisplayedStrength(averageStrength);
					}
				}
			}
		}
		else//display stats of selected person
		{
			locationScroll.Visible = false;
			LocationUI.Visible = false;
			peopleScroll.Visible = true;
			PersonUI.Visible = true;

			//update sliders to match the selected person's opinions
			Individual individual = peopleManager.peopleHere[selected];
			//update interact chance slider to match the selected person's interact chance
			interactChanceSlider.SetValueNoSignal(individual.interactChance * 100);

			//get each UIrow in personUI 
			foreach (Node child in PersonUI.GetChildren())
			{
				if (child is not UiRow row)//skip if not a UiRow
					continue;

				bool found = false;
				foreach (Opinion personOpinion in individual.opinions)
				{//check each opinion in the selected individual to see if it matches the row's opinion
					if (personOpinion.getName() == row.opinion.getName())
					{
						row.SetDisplayedValue(personOpinion.value);
						row.SetDisplayedStrength(personOpinion.strength);
						found = true;
						break;
					}
				}

				if (!found)//only warn if there is no opinions
					GD.PushWarning($"No opinion found for '{row.opinion.getName()}'.");
			}

		}
	}

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("testButton"))
		{//test button to print the selected person's opinions
			if(peopleManager.selectedPersonID != -1)
			{
				Individual selectedPerson = peopleManager.peopleHere[peopleManager.selectedPersonID];
				selectedPerson.printInfo();
			}
			else
			{
				GD.Print("No person is currently selected.");
			}
		}
	}

	//probablly need to make a different ui for initializing vs simulating
	//one ui with sliders and shit
	//another ui with just bars or numbers or text

}
