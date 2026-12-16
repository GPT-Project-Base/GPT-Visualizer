using Godot;
using System;


public partial class UiRow : HBoxContainer
{
	[Export] public Opinion opinion;

	[Export] public string name;
	[Export] public float value;
	[Export] public float strength;
	
	//nodes
	[Export] private Label nameLabel;
	[Export] private Label valueLabel;
	[Export] private Label strengthLabel;
	[Export] private HSlider opinionValueSlider;
	[Export] private HSlider opinionStrengthSlider;
	
	public override void _Ready()
	{
		//GD.Print("UiRow ready");
		//GD.Print("name: "+name);
		//GD.Print("value: "+value);
		//GD.Print("strength: "+strength);
		SetDisplayedStrength(strength);
		SetDisplayedValue(value);
	}

	public void setOpinion(Opinion inp){
		opinion = inp;
		name = inp.getName();
		value = 0F;
		strength = 0.5F;
		//apply to ui
		nameLabel.Text = name;
		SetDisplayedValue(inp.value);
		SetDisplayedStrength(inp.strength);
	}

	private void _on_h_slider_value_changed(float v){
		value = v/100.0F;
		valueLabel.Text = "V: " + value.ToString("F3");
	}
	
	private void _on_strength_sldier_value_changed(float v){
		strength = v/100.0F;
		strengthLabel.Text = "S: " + strength.ToString("F3");
	}

	public void SetDisplayedValue(float newValue)
	{
		opinionValueSlider.SetValueNoSignal(newValue * 100);
		value = (float)(opinionValueSlider.Value / 100.0);
		valueLabel.Text = "V: " + value.ToString("F3");
	}

	public void SetDisplayedStrength(float newStrength)
	{
		opinionStrengthSlider.SetValueNoSignal(newStrength * 100);
		strength = (float)(opinionStrengthSlider.Value / 100.0);
		strengthLabel.Text = "S: " + strength.ToString("F3");
	}

	//public UiRow(Opinion op)
	//{
	//	this.name = op.getName();
	//	this.value = 0F;
	//}

}
