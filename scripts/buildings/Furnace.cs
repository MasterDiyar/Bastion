using Godot;
using System;
using Generations.scripts.buildings;

public partial class Furnace : Building, IEnergy
{
	[Export] public float CapacityEnergy { get; set; } = 1000;
	[Export] public float StoredEnergy { get; set; } = 0;
	public float Min = 0.5f, Max = 2.5f; 
	public float MinLock = 0.5f, MaxLock = 2.5f;
	public float CurrentEnergy = 1;
	public override void _Ready()
	{
		EnergyManager.Instance.OnDefecit += Extra;
	}

	private void Extra()
	{
		CurrentEnergy += .1f;
		if (CurrentEnergy > MaxLock) {
			CurrentEnergy = MaxLock;
		}
	}
}
