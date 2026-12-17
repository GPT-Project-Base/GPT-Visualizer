using Godot;
using System;

public partial class RefreshTimer : Timer
{
	private void _on_frame_select_slider_drag_started(){
		Stop();
		SetWaitTime(0.5F);
	}
	
	private void _on_frame_select_slider_drag_ended(bool changed){
		GD.Print("sliderstopped");
		Start();
	}
}
