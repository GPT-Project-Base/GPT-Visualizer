using Godot;
using System;

public partial class AverageRow : HBoxContainer
{
	public Opinion opinion;
	[Export] public Label nameLabel;
	[Export] public Label valueLabel;
	[Export] public Label strengthLabel;


	public void setOpinion(Opinion op)
	{
		opinion = op;
		nameLabel.Text = op.getName();
		SetDisplayedValue(op.value);
		SetDisplayedStrength(op.strength);
	}

	public void SetDisplayedValue(float newValue)
	{
		valueLabel.Text = ("Average value: " + newValue.ToString("F2"));
	}

	public void SetDisplayedStrength(float newStrength)
	{
		strengthLabel.Text = ("Average strength: " + newStrength.ToString("F2"));
	}

}
