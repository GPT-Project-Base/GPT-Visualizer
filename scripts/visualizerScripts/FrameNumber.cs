using Godot;
using System;

public partial class FrameNumber : Label
{
	private void _on_frame_select_slider_value_changed(float value){
		Text = value.ToString();
	}
	
	public void setNumberToLabel(int num){
		Text = num.ToString();
	}
}
