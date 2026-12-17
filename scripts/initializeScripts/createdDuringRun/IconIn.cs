using Godot;
using System;


public partial class IconIn : Sprite2D
{
	
	[Export] private Individual individual;
	
	
	public void setIconFromOpinions()
	{
		//get the average value of all opinions in the individual
		float averageOpinionValue = 0;
		if (individual.opinions.Count > 0)
		{
			foreach (Opinion opinion in individual.opinions)
			{
				averageOpinionValue += opinion.value;
			}
			averageOpinionValue /= individual.opinions.Count;
		}

		//set the frame based on the average opinion value
		if (averageOpinionValue > 0.5f)
		{
			Frame = 0;
		}
		else if (averageOpinionValue < -0.5f)
		{
			Frame = 2;
		}
		else
		{
			Frame = 1;
		}
	}

}
