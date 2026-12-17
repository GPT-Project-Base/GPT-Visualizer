using Godot;
using System;

public partial class FrameManager : Node
{
	[Export] public int Frame;
	
	[Export]private HSlider frameSelectSlider;
	private FrameNumber frameNumber;
	
	public override void _Ready()
	{
		frameSelectSlider = GetNode<HSlider>($"../ColorRect/FrameSelectSlider");
		
		frameSelectSlider.MaxValue = OpinionsManager.Instance.Frames;
		
		frameNumber = GetNode<FrameNumber>($"../ColorRect/HBoxContainer/frameNumber");

		//refresh(0);
		//make it refresh when the data is recieved
	}
	
	private void _on_refresh_timer_timeout(){
		refresh((int)frameSelectSlider.Value);
	}

	public void refresh(int newFrame)
	{
		var loader = GetNode<LoadManagerV>("../loadManager");
		if (!loader.LoadFrame(newFrame))
			return;

		Frame = newFrame;
		frameNumber.setNumberToLabel(Frame);
		GD.Print($"Getting Frame: {Frame}");
		frameSelectSlider.SetValueNoSignal((float)Frame);
	}

	private void _on_right_button_pressed(){
		int newFrame = Frame;
		if(Frame < APIManager.Instance.MaxFrames){
			newFrame += 1;
		}
		refresh(newFrame);
	}
	
	private void _on_left_button_pressed(){
		int newFrame = Frame;
		if(Frame > 0){
			newFrame -= 1;
		}
		refresh(newFrame);
	}
	
	private void _on_full_left_button_pressed(){
		int newFrame = Frame;
		if(Frame > 10){
			newFrame -= 10;
		}
		refresh(newFrame);
	}
	
	private void _on_full_right_button_pressed(){
		int newFrame = Frame;
		if(Frame < APIManager.Instance.MaxFrames-10)
		{
			newFrame += 10;
		}
		refresh(newFrame);
	}
	
}
