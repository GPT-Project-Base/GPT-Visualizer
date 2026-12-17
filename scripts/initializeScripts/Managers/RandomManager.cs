using Godot;
using System;

public partial class RandomManager : Node
{
	[Export] public PeopleManager peopleManager;
	[Export] public LocationManager locationManager;

	public Godot.Collections.Array<string> names = 
	[
		"juan", "michael", "steve", "anna", "lisa", "bob", "barney",
		"alice", "tom", "jerry", "susan", "nancy", "paul", "mark", "julia",
		"john", "mary", "david", "linda", "robert", "patricia", "james",
		"terry", "pikachu", "amelia", "benjamin", "chloe", "daniel", "emma",
		"felix", "grace", "henry", "isabella", "jack", "karen", "leo",
		"mia", "noah", "olivia", "oscar", "quinn", "rachel", "sam",
		"taylor", "victoria", "william", "xavier", "zoe", "aaron",
		"beatrice", "caleb", "delilah", "ethan", "fatima", "gideon",
		"hannah", "ian", "jasmine", "kai", "lauren", "mateo", "nora",
		"owen", "penelope", "quentin", "ruby", "sebastian", "tristan",
		"ursula", "violet", "wyatt", "yasmin", "zachary"
	];

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if(OpinionsManager.Instance.RandomizePopulation)
		{
			GD.Print("RandomManager ready");
			GD.Print("NumLocations: " + OpinionsManager.Instance.NumLocations);
			GD.Print("NumPeople: " + OpinionsManager.Instance.NumPeople);
			RandomlyInitializeData(OpinionsManager.Instance.NumLocations, OpinionsManager.Instance.NumPeople);
			RandomizeOpinions();
		}
		locationManager.deselect();
	}

	public void RandomlyInitializeData(uint numLocations, uint numPeople)
	{
		//add locations
		for (int i = 0; i < numLocations; i++)
		{
			locationManager.AddLocation();
			

		}
		//foreach(Location location in locationManager.Locations)
		//{
			//set the type of location to a random index 0-2
			//location._on_option_button_item_selected((int)GD.RandRange(0, 2));
		//}

		//add people to random locations
		for(int i = 0; i < numPeople; i++)
		{
			string randomName = names[(int)GD.RandRange(0, names.Count - 1)];
			locationManager.Locations[(int)GD.RandRange(0, numLocations)].AddIndividual(randomName);

			//randomize opinions for each individual
		}

	}

	public void RandomizeOpinions()
	{
		//randomize opinions for each individual in each location in OpinionsManager PeopleInLocations 2D array
		int peopleCount = OpinionsManager.Instance.PeopleInLocations.Count;
		for (int i = 0; i < peopleCount; i++)
		{
			int peopleInLocation = OpinionsManager.Instance.PeopleInLocations[i].Count;
			for (int j = 0; j < peopleInLocation; j++)
			{
				Individual individual = OpinionsManager.Instance.PeopleInLocations[i][j];
				individual.interactChance = (float)GD.RandRange(0.0,1.0);
				foreach (Opinion opinion in individual.opinions)
				{
					float randVal = (float)GD.RandRange(-1.0, 1.0);
					float randStr = (float)GD.RandRange(0.0, 1.0);
					//GD.Print($"{randVal}, : {randStr}");
					opinion.value = randVal;
					opinion.strength = randStr;
				}
			}
		}
	}

}
