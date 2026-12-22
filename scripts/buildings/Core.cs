using Godot;
using System;
using Generations.scripts.buildings;
using Generations.scripts.world;


public partial class Core : Building, IEnergyStorage, IEnergyProducer, IHasInput, IHasOutput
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

	public bool CanTake(ResourceType type, float amount) => ResourceManager.Instance.CanConsumeResource(type, amount);
	public void Take(ResourceType type, float amount) =>
		ResourceManager.Instance.RemoveResource(type, amount);
	

	public bool CanPut { get; set; } = true;
	public void Put(ResourceType type, float amount)=>
		ResourceManager.Instance.AddResource(type, amount);

}