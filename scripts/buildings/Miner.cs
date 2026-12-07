using Godot;
using System;
using Generations.scripts.buildings;

public partial class Miner : Building
{
	public override float TotalEnergyConsumption => base.TotalEnergyConsumption * GlobalUpgrades.Instance.MinerEnergyConsumptionModifier;

	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
