using Godot;
using System;
using Generations.scripts.buildings;

public partial class Core : Building, IEnergy
{
	[Export] public float CapacityEnergy { get; set; } = 1000;
	[Export] public float StoredEnergy { get; set; } = 0;
	public override void _Ready()
	{
		base._Ready();
	}
	public override void _Process(double delta)
	{
	}
}
