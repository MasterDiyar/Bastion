using Godot;
using System;
using Generations.scripts.buildings;
using Generations.scripts.game;
using Godot.Collections;

public partial class EnergyManager : Node, IManager
{
	public static EnergyManager Instance;
	public float TotalEnergyIn = 0;
	public float TotalEnergyOut = 0;
	public float SavedEnergy = 0;
	public float MaxStorageEnergy = 0;
	public bool Proficit => TotalEnergyIn - TotalEnergyOut > 0;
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
		SavedEnergy += TotalEnergyIn -  TotalEnergyOut;
		if (!Proficit) {
			EmitSignalOnDefecit();
		} 
		if (SavedEnergy > MaxStorageEnergy) SavedEnergy = MaxStorageEnergy;
		else if (SavedEnergy < 0) {
			SavedEnergy = 0;
		}
		
	}

	public void Reset()
	{
		
	}

	public override string ToString()
	{
		return $"In: {TotalEnergyIn:F1}\nOut: {TotalEnergyOut:F1}\nSaved: {SavedEnergy:F1}";
	}
	
	public void OnRecalculate(Dictionary<Vector2I, Building> buildings)
	{
		TotalEnergyIn = 0;
		TotalEnergyOut = 0;
		foreach (var building in buildings.Values) {
			TotalEnergyOut += (building.IsWorking) ? building.TotalEnergyConsumption : 0;
			TotalEnergyIn += building.EnergyProductionRate; //TODO remake it plz
		}
	}
	
	[Signal] public delegate void OnDefecitEventHandler();
}
