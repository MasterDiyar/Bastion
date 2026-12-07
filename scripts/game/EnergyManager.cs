using Godot;
using System;
using Generations.scripts.game;

public partial class EnergyManager : Node, IManager
{
	public static EnergyManager Instance;
	public float TotalEnergyIn = 0;
	public float TotalEnergyOut = 0;
	public float SavedEnergy = 0;
	public override void _Ready()
	{
		if (Instance != null)
			Instance = this;
		else {
			QueueFree();
			return;
		}
		
		
	}

	public override void _Process(double delta)
	{
	}

	public void Reset()
	{
		
	}

	public override string ToString()
	{
		return $"In: {TotalEnergyIn:F1}\nOut: {TotalEnergyOut:F1}\nSaved: {SavedEnergy:F1}";
	}
}
