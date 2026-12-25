using System.Collections.Generic;
using Godot;

namespace Generations.scripts.buildings;

public partial class DroneControllerBuilding : StaticBody2D
{
	public float DroneCount = 2;
	public int MaxInCount = 3, MaxOutCount = 3;
	List<Building> InBuilding, OutBuilding;
	List<ResourceDrone> ResourceDrones;
	public override void _Ready()
	{
	}

	public override void _Process(double delta)
	{
	}
}

public enum PriorityFlag
{
	FirstToLast,
	LastToFirst,
	Random
}