using Godot;
using System;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

public partial class APIManager : Node
{
	public static APIManager Instance { get; private set; }

	public override void _Ready()
	{
		Instance = this;
	}

	//Project initialization DTO
	[Export] public string name;     // json: "name"
	[Export] public uint Seed;        // json: "seed"
	[Export] public uint MaxFrames;   // json: "max_Frames"
	[Export] Godot.Collections.Array<OpinionExport> Opinions;   // json: "opinions"
	[Export] Godot.Collections.Array<OpinionState> OpinionStates; 
	[Export] Godot.Collections.Array<LocationExport> Locations; // json: "locations"
	[Export] Godot.Collections.Array<LocationState> LocationStates;
	[Export] Godot.Collections.Array<PersonExport> Agents;      // json: "agents"
	//Godot.Collections.Array<RelationData> RelationState; //json: "relations"

	//export one big json object which contains arrays of smaller json objects
	//for each of the above arrays(opinions, locations, agents, raltions(eventually))public

	public bool saveDataToDTO()
	{
		//save opinions to DTO
		Opinions = new Godot.Collections.Array<OpinionExport>();
		foreach (OpinionData op in OpinionsManager.Instance.SavedOpinions)
		{
			OpinionExport opE = new OpinionExport();
			//opE id is the index of the opinion in the SavedOpinions array
			opE.id = (uint)op.OpinionID;
			opE.Topic = op.Name;
			Opinions.Add(opE);
		}
		//save locations to DTO
		Locations = new Godot.Collections.Array<LocationExport>();
		foreach (LocationData loc in OpinionsManager.Instance.SavedLocations)
		{
			LocationExport locE = new LocationExport();
			locE.id = (uint)loc.Id;
			locE.LinkedLocs = loc.connectedIds;
			Locations.Add(locE);
		}

		//save agents to DTO
		Agents = new Godot.Collections.Array<PersonExport>();
		OpinionStates = new Godot.Collections.Array<OpinionState>();
		LocationStates = new Godot.Collections.Array<LocationState>();
		foreach (LocationData loc in OpinionsManager.Instance.SavedLocations)
		{
			foreach (PersonData person in loc.People)
			{
				PersonExport personE = new PersonExport();
				personE.id = (uint)person.GlobalID;
				personE.name = person.Name;
				personE.susceptibility = person.InfluenceChance;
				personE.willingness = person.InteractChance;
				//personE.startingLocation = (uint)person.LocationID;
				Agents.Add(personE);

				//save opinions for each agent to OpinionStates DTO
				foreach (OpinionData opinion in person.Opinions)
				{
					OpinionState opinionState = new OpinionState();
					opinionState.AgentID = personE.id;
					opinionState.OpinionID = opinion.OpinionID;
					opinionState.Value = opinion.Value;
					opinionState.Confidence = opinion.Strength;
					opinionState.FrameID = 0;
					OpinionStates.Add(opinionState);
				}

				//create LocationState for each agent
				LocationStates.Add(new LocationState
				{
					AgentID = personE.id,
					LocationID = (uint)loc.Id,
					FrameID = 0
				});

			}
		}
		
		return true;

	}

	public bool SaveProjectJson(string path)
	{
		string json = ExportProjectJson(path);
		if (json == null)
			return false;
		return true;
	}

	public string ExportProjectJson(string path)
	{
		var opinions = new Godot.Collections.Array<Godot.Collections.Dictionary>();
		if (Opinions != null)
			foreach (var o in Opinions)
				opinions.Add(new Godot.Collections.Dictionary { {"id", o.id }, { "topic", o.Topic } });

		var locations = new Godot.Collections.Array<Godot.Collections.Dictionary>();
		if (Locations != null)
			foreach (var l in Locations)
				locations.Add(new Godot.Collections.Dictionary { { "id", l.id }, { "links", l.LinkedLocs } });

		var agents = new Godot.Collections.Array<Godot.Collections.Dictionary>();
		if (Agents != null)
			foreach (var a in Agents)
				agents.Add(new Godot.Collections.Dictionary
			{
				{ "agent_id", a.id },
				{ "name", a.name },
				{ "susceptibility", a.susceptibility },
				{ "willingness", a.willingness }
				//,{ "starting_location", a.startingLocation }
			});

		var opinionStates = new Godot.Collections.Array<Godot.Collections.Dictionary>();
		if (OpinionStates != null)
			foreach (var os in OpinionStates)
				opinionStates.Add(new Godot.Collections.Dictionary
				{
					{ "agent_id", os.AgentID },
					{ "opinion_id", os.OpinionID },
					{ "value", os.Value },
					{ "confidence", os.Confidence },
					{ "frame_id", os.FrameID }
				});
		var locationStates = new Godot.Collections.Array<Godot.Collections.Dictionary>();
		if (LocationStates != null)
			foreach (var ls in LocationStates)
				locationStates.Add(new Godot.Collections.Dictionary
				{
					{ "agent_id", ls.AgentID },
					{ "location_id", ls.LocationID },
					{ "frame_id", ls.FrameID }
				});


		var root = new Godot.Collections.Dictionary
		{
			{ "name", name },
			{ "seed", Seed },
			{ "max_frames", MaxFrames },
			{ "agents", agents },
			{ "opinions", opinions },
			{"opinion_states", opinionStates},
			{ "locations", locations },
			{"location_states", locationStates},
			{ "relation_state", new Godot.Collections.Array()}
		};

		string json = Json.Stringify(root, "\t", false);
		using var file = FileAccess.Open(path, FileAccess.ModeFlags.Write);
		if (file == null)
		{
			GD.PushError($"Could not open {path}: {FileAccess.GetOpenError()}");
			return null;
		}
		file.StoreString(json);
		GD.Print($"Exported project JSON to: {ProjectSettings.GlobalizePath(path)}");
		return json;
	}

	public async Task<bool> SendProjectJson(string json)
	{
		var request = new HttpRequest();
		AddChild(request);
		request.Timeout = 15;

		try
		{
			Error error = request.Request(
				"http://localhost:8080/project",
				new[] { "Content-Type: application/json" },
				HttpClient.Method.Post,
				json
			);

			if (error != Error.Ok)
			{
				GD.PushError($"Could not start project request: {error}");
				return false;
			}

			var response = await ToSignal(request, HttpRequest.SignalName.RequestCompleted);
			var result = (HttpRequest.Result)response[0].AsInt32();
			int statusCode = response[1].AsInt32();
			string responseBody = Encoding.UTF8.GetString(response[3].AsByteArray());

			if (result != HttpRequest.Result.Success || statusCode != 201)
			{
				GD.PushError(
					$"Project request failed: result={result}, HTTP={statusCode}, body={responseBody}");
				return false;
			}

			GD.Print("Project sent to backend successfully.");
			return true;
		}
		finally
		{
			request.QueueFree();
		}
	}

	private bool pollingEngine;
	private bool stopEnginePolling;

	public async Task PollEngineEvents()
	{
		if (pollingEngine)
		{
			GD.PushWarning("Engine event polling is already running.");
			return;
		}

		pollingEngine = true;
		stopEnginePolling = false;

		try
		{
			while (!stopEnginePolling)
			{
				await GetEngineEvent();

				if (!stopEnginePolling)
					await Task.Delay(TimeSpan.FromSeconds(1));
			}
		}
		finally
		{
			pollingEngine = false;
		}
	}

	public void StopEnginePolling()
	{
		stopEnginePolling = true;
	}

	private async Task GetEngineEvent()
	{
		var request = new HttpRequest();
		AddChild(request);
		request.Timeout = 10;

		try
		{
			Error error = request.Request("http://localhost:8080/event/engine");

			if (error != Error.Ok)
			{
				GD.PushError($"Could not start engine event request: {error}");
				return;
			}

			var response = await ToSignal(request, HttpRequest.SignalName.RequestCompleted);
			var result = (HttpRequest.Result)response[0].AsInt32();
			int statusCode = response[1].AsInt32();
			string body = Encoding.UTF8.GetString(response[3].AsByteArray());

			if (result != HttpRequest.Result.Success || statusCode != 200)
			{
				GD.PushError(
					$"Engine event request failed: result={result}, HTTP={statusCode}, body={body}");
				return;
			}

			try
			{
				using JsonDocument document = JsonDocument.Parse(body);
				JsonElement root = document.RootElement;

				if (root.ValueKind != JsonValueKind.Object ||
					!root.TryGetProperty("status", out JsonElement status) ||
					status.ValueKind != JsonValueKind.String)
				{
					GD.PushError($"Engine event response has no valid status: {body}");
					return;
				}

				string engineStatus = status.GetString();
				GD.Print($"Engine event status: {engineStatus}");

				if (engineStatus == "DONE")
				{
					StopEnginePolling();

					if (!await DownloadProjectStates())
						GD.PushError("Engine finished, but downloading project states failed.");
				}
			}
			catch (JsonException ex)
			{
				GD.PushError($"Invalid engine event JSON: {ex.Message}");
			}
		}
		finally
		{
			request.QueueFree();
		}
	}

	public async Task<bool> DownloadProjectStates()
	{
		var request = new HttpRequest();
		AddChild(request);
		request.Timeout = 15;

		try
		{
			Error error = request.Request("http://localhost:8080/project/state");
			if (error != Error.Ok)
			{
				GD.PushError($"Could not start state request: {error}");
				return false;
			}

			var response = await ToSignal(request, HttpRequest.SignalName.RequestCompleted);
			var result = (HttpRequest.Result)response[0].AsInt32();
			int statusCode = response[1].AsInt32();
			string body = Encoding.UTF8.GetString(response[3].AsByteArray());

			if (result != HttpRequest.Result.Success || statusCode != 200)
			{
				GD.PushError(
					$"State request failed: result={result}, HTTP={statusCode}, body={body}");
				return false;
			}

			try
			{
				using JsonDocument document = JsonDocument.Parse(body);
				JsonElement root = document.RootElement;

				if (root.ValueKind != JsonValueKind.Object ||
					!root.TryGetProperty("opinion_states", out JsonElement opinions) ||
					opinions.ValueKind != JsonValueKind.Array ||
					!root.TryGetProperty("location_states", out JsonElement locations) ||
					locations.ValueKind != JsonValueKind.Array)
				{
					GD.PushError("State response is missing opinion_states or location_states arrays.");
					return false;
				}

				if (!SaveStateFile("user://opinion_states.json", opinions.GetRawText()))
					return false;

				if (!SaveStateFile("user://location_states.json", locations.GetRawText()))
					return false;

				GD.Print("Downloaded opinion and location states.");
				return true;
			}
			catch (JsonException ex)
			{
				GD.PushError($"Invalid project state JSON: {ex.Message}");
				return false;
			}
		}
		finally
		{
			request.QueueFree();
		}
	}

	private bool SaveStateFile(string path, string json)
	{
		using var file = Godot.FileAccess.Open(path, Godot.FileAccess.ModeFlags.Write);
		if (file == null)
		{
			GD.PushError($"Could not open {path}: {Godot.FileAccess.GetOpenError()}");
			return false;
		}

		file.StoreString(json);
		file.Flush();

		if (file.GetError() != Error.Ok)
		{
			GD.PushError($"Could not write {path}: {file.GetError()}");
			return false;
		}

		GD.Print($"Saved states to {ProjectSettings.GlobalizePath(path)}");
		return true;
	}

}
