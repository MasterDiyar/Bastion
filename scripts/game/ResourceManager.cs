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

	public override void _Ready()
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
		EmitSignalResourceChanged(type, Resources[type]); // раньше не было — UI не видел трату
	}

	public bool CanConsumeResource(ResourceType type, float amount) => Resources[type] >= amount;

	/// <summary>Хватает ли ресурсов на всю стоимость. Одинаковые типы в массиве суммируются.</summary>
	public bool CanAfford(ResourceCost[] costs, float multiplier = 1f)
	{
		if (costs == null || costs.Length == 0) return true;

		foreach (var (type, amount) in Sum(costs, multiplier))
			if (!CanConsumeResource(type, amount))
				return false;
		return true;
	}

	/// <summary>Списать стоимость, если хватает. Либо всё, либо ничего.</summary>
	public bool TrySpend(ResourceCost[] costs, float multiplier = 1f)
	{
		if (!CanAfford(costs, multiplier)) return false;
		if (costs == null) return true;

		foreach (var (type, amount) in Sum(costs, multiplier))
			RemoveResource(type, amount);
		return true;
	}

	private static Dictionary<ResourceType, float> Sum(ResourceCost[] costs, float multiplier = 1f)
	{
		var total = new Dictionary<ResourceType, float>();
		foreach (var c in costs) {
			if (c == null || c.Amount <= 0) continue;
			total[c.Type] = total.GetValueOrDefault(c.Type) + ButtonResource.ScaleAmount(c.Amount, multiplier);
		}
		return total;
	}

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