using Godot;
using System;

public partial class UiRow : HBoxContainer
{
	[Export] public Opinion opinion;
	
	[Export] public float value;
	
	//nodes
	[Export] private Label name;
	[Export] private HSlider opinionStrengthSlider;
	
	public void setOpinion(Opinion inp){
		opinion = inp;
		value = 0F;
		//apply to ui
		name.Text = value+inp.getName();
		opinionStrengthSlider.Value = value*100;
	}

	private void _on_h_slider_value_changed(float v){
		value = v/100.0F;
		name.Text = value + opinion.getName();
	}

}
