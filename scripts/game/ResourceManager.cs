using Godot;
using System;
using System.Collections.Generic;
using Generations.scripts.game;
using Generations.scripts.world;

public partial class ResourceManager : Node, IManager
{
	public static ResourceManager Instance;
	
	public Dictionary<ResourceType, float> Resources = new(){
		{ ResourceType.Copper, 0}, { ResourceType.Iron, 0},
		{ ResourceType.Wood, 0}, { ResourceType.Coal , 0},
		{ ResourceType.Silicon, 0}, { ResourceType.Processors, 0},
		{ ResourceType.Steel , 0}, { ResourceType.Food, 0}
	};
	
	public Dictionary<ResourceType, float> DefaultOutput = new(){
		{ ResourceType.Copper, 8}, { ResourceType.Iron, 4},
		{ ResourceType.Wood, 12}, { ResourceType.Coal , 10},
		{ ResourceType.Silicon, 8}, { ResourceType.Processors, 0},
		{ ResourceType.Steel , 0}, { ResourceType.Food, 20}
	};


	public int HumanCount = 0;
	public int InWork = 0;
	
	public override void _EnterTree()
	{
		if (Instance == null)
			Instance = this;
		else {
			QueueFree();
			return;
		}
	}

	public void AddResource(ResourceType type, float amount)
	{
		Resources[type] += amount;
		EmitSignalResourceChanged(type, Resources[type]);
	}

	public void RemoveResource(ResourceType type, float amount)
	{
		Resources[type] -= amount;
	}

	public bool CanConsumeResource(ResourceType type, float amount) => Resources[type] >= amount;
	

	public void Reset()
	{
		Resources = new Dictionary<ResourceType, float> {
				{ ResourceType.Copper, 0},
				{ ResourceType.Iron, 0},
				{ ResourceType.Wood, 0},
				{ ResourceType.Coal , 0},
				{ ResourceType.Silicon, 0},
				{ ResourceType.Processors, 0},
				{ ResourceType.Steel , 0},
				{ ResourceType.Food, 0}
			};
		EmitSignalResourceReset();
	}

	public void AddPeople(int value)
	{
		HumanCount += value;
		EmitSignalHumanChanged(HumanCount, InWork);
	}

	public void GoToWork(int value)
	{
		InWork += value;
		EmitSignalHumanChanged(HumanCount, InWork);
	}

	[Signal] public delegate void HumanChangedEventHandler(int total, int at_work);
	[Signal] public delegate void ResourceChangedEventHandler(ResourceType type, float amount);
	[Signal] public delegate void ResourceResetEventHandler();
}
