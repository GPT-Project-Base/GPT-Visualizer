using Godot;
using System;
//using System.Collections.Generic;

[GlobalClass]
public partial class Location : Control
{
	[Signal] public delegate void PersonAddedEventHandler(int locationID);


	//data
	[Export] public string LocationName { get; set; } = "Location Name";
	[Export] public int LocationID { get; set; } = 0;
	//[Export]
	//public List<Individual> PeopleHere = new List<Individual>();
	[Export] public Godot.Collections.Array<Individual> PeopleHere;
	//[Export] public int Frame;
	
	//assets
	[Export] private Label nameLabel;
	[Export] private Control gridContainer;
	//[Export] private ScrollContainer scrollContainer;
	[Export] private LineEdit nameInpt;
	[Export] private ColorRect selectedIndicatorF;
	[Export] private ColorRect selectedIndicatorT;
	[Export] public PackedScene individualObject;
	[Export] public OptionButton typeDropdown;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		nameLabel.Text = LocationID.ToString();
		//_on_option_button_item_selected(0);
		//_on_option_button_item_selected();
		int type = (int)GD.RandRange(0, 2);
		_on_option_button_item_selected(type);
		typeDropdown.Selected = type;
	}
	
	public void AddIndividual(string name)
	{//add individual with name and set id to position in list
		if (individualObject == null)
		{
			GD.PushError("Individual scene is not assigned.");
			return;
		}

		Individual individual = individualObject.Instantiate<Individual>();
		individual.id = PeopleHere.Count + 1;
		individual.name = name;
		individual.locationId = LocationID;
		individual.interactChance = 0.5F;
		gridContainer.AddChild(individual);
		PeopleHere.Add(individual);

		OpinionsManager.Instance.PeopleInLocations[LocationID - 1].Add(individual);

	}

	public void SetLocationId(int id)
	{
		LocationID = id;
		nameLabel.Text = id.ToString();
		_on_option_button_item_selected(typeDropdown.Selected);

		foreach (Individual person in PeopleHere)
			person.locationId = id;
	}

	public override void _Input(InputEvent @event)
	{
		//when the testButton is pressed and the nameInpt is not empty, print the nameInpt text
		//if (@event.IsActionPressed("testButton") )
		//{
		//	GD.Print(nameInpt.Text);
		//}
		if(@event.IsActionPressed("Enter") && selectedIndicatorT.Visible == true){
			_on_button_pressed();
		}
	}

	private void _on_button_pressed()
	{
		if(!string.IsNullOrEmpty(nameInpt.Text))
		{//only add individual if nameInpt has text then clear the text
			AddIndividual(nameInpt.Text);
			nameInpt.Text = "";
			EmitSignal(SignalName.PersonAdded, LocationID);
		}else{
			var newName = "juan " + (PeopleHere.Count + 1);
			AddIndividual(newName);
			nameInpt.Text = "";
			EmitSignal(SignalName.PersonAdded, LocationID);
		}
	}

	public void isSelected(bool selected){
		selectedIndicatorF.Visible = !selected;
		selectedIndicatorT.Visible = selected;
	}
	
	public void removePerson(int personID)
	{
		foreach (Individual individual in PeopleHere)
		{
			if (individual.id == personID)
			{
				PeopleHere.Remove(individual);
				individual.QueueFree();
				break;
			}
		}
	}
	public void _on_option_button_item_selected(int ind)
	{
		
		string type;
		//switch case based on ind
		switch (ind)
		{
			case 0:
				type = "Home";
				break;
			case 1:
				type = "Office";
				break;
			case 2:
				type = "Restaurant";
				break;
			default:
				type = "Location";
				break;
		}
		GD.Print($"{ind}: "+type);
		LocationName = LocationID + " - " + type;

	}
}
