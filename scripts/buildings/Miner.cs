using Godot;
using System;
using Generations.scripts.buildings;
using Generations.scripts.world;

public partial class Miner : Building
{
	public override float TotalEnergyConsumption => base.TotalEnergyConsumption * GlobalUpgrades.Instance.MinerEnergyConsumptionModifier;
	[Export] private Timer MineTimer;
	public ResourceType Type;

	public override void _Ready()
	{
		base._Ready();
	}

	public override void _Process(double delta)
	{
	}
}
