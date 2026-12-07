using Godot;
using System;

[GlobalClass]
public partial class Opinion : Node
{
	public String name;
	public float value;//range -1,1
	public float strength;// range 0,1

	public Opinion(){
		this.name = "Burger";
		this.value = 0F;
		this.strength = 0.5F;
	}

	public Opinion(String name){
		this.name = name;
		this.value = 0F;
		this.strength = 0.5F;
	}

	public string getName()
	{
		return name;
	}

}
