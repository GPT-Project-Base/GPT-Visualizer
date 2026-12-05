using Godot;
using System;

public partial class SelectedUI : Node
{

	[Export] public Container locationScroll;
	[Export] public VBoxContainer LocationUI;
	[Export] public Container peopleScroll;
	[Export] public VBoxContainer PersonUI;
	
	[Export]public LocationManager locationManager;
	[Export]public PeopleManager peopleManager;

	[Export] private PackedScene uiRowScene;

	public override void _Ready()
	{
		//locationManager = GetNode<LocationManager>("/root/LocationManager");
		GD.Print(locationManager.selectedLocationID);

		//attach UI rows for everey opinion in OpinionsManager.Instance.OpinionList
		foreach (Opinion op in OpinionsManager.Instance.OpinionList)
		{
			//GD.Print(op.getName());
			//create a new row for the opinion
			var row = uiRowScene.Instantiate<UiRow>();
			//add the row as child to PersonUI
			PersonUI.AddChild(row);
			//set opinion to row
			row.setOpinion(op);
		}

	}

	//switch between location and person UI

	private void _on_people_manager_selected_person_changed(int selected)
	{
		//set loccation ui if no individual is selected, person ui otherwise
		if (selected == -1)
		{
			locationScroll.Visible = true;
			LocationUI.Visible = true;
			peopleScroll.Visible = false;
			PersonUI.Visible = false;
		}
		else
		{
			locationScroll.Visible = false;
			LocationUI.Visible = false;
			peopleScroll.Visible = true;
			PersonUI.Visible = true;
		}
	}
	
	//probablly need to make a different ui for initializing vs simulating
	//one ui with sliders and shit
	//another ui with just bars or numbers or text

}
