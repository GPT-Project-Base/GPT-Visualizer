using Godot;
using System;

public partial class OpinionLabel : HBoxContainer
{
	[Export] private Label nameLabel;
	[Export] private Label valueLabel;
	[Export] private Label strengthLabel;
	[Export] public string name;

	public void setName(string inp){
		name = inp;
		nameLabel.Text = ""+inp + ":";
	}
	
	public void setValue(float inp){
		valueLabel.Text = inp.ToString("F3");
	}
	
	public void setStrength(float inp){
		strengthLabel.Text = inp.ToString("F3");
	}
	
	public string getName(){
		return name;
	}
	
	
}
