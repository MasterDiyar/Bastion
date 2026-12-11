using Godot;
using System;
using Generations.scripts.buildings;


public partial class Core : Building, IEnergyStorage, IEnergyProducer
{
	[Export] public float CapacityEnergy { get; set; } = 1000;
	[Export] public float StoredEnergy { get; set; } = 0;

	/// <summary>Бесплатная энергия в секунду, без топлива.</summary>
	[Export] public float PassiveOutput = 50f;

	public bool Dispatchable => false;

	public float Produce(float requested, float delta)
	{
		return PassiveOutput * delta;
	}

	public override void _Ready()
	{
		base._Ready();
	}
}