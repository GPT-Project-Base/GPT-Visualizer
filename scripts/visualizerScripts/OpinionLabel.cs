using Godot;
using System;

public partial class OpinionLabel : HBoxContainer
{
	[Export] private Label nameLabel;
	[Export] private Label valueLabel;
	[Export] private Label strengthLabel;
	
	public void setName(string inp){
		nameLabel.Text = inp + ": ";
	}
	
	public void setValue(float inp){
		valueLabel.Text = inp.ToString();
	}
	
	public void setStrength(float inp){
		strengthLabel.Text = inp.ToString();
	}
	
	
}
