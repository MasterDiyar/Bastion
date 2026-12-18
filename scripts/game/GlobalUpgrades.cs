using Godot;
using System;
using Generations.scripts.game;

public partial class GlobalUpgrades : Node, IManager
{
	public static GlobalUpgrades Instance;
	
	public float TotalEnergyConsumptionModifier = 1f;

	public float MiningSpeedModifier = 1f;
	public float ResourceGainModifier = 1f;
	public float MinerEnergyConsumptionModifier = 1f;
	public float MinerMaxCapacityModifier = 5f;
	
	
	public override void _EnterTree()
	{
		if (Instance == null)
			Instance = this;
		else {
			QueueFree();
			return;
		}
		
	}

	public void Reset()
	{
		
	}
	
}
