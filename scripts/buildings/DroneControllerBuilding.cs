using System.Collections.Generic;
using Godot;

namespace Generations.scripts.buildings;

public partial class DroneControllerBuilding : Building
{
	public float DroneCount = 2;
	public int MaxInCount = 3, MaxOutCount = 3;
	List<Building> InBuilding, OutBuilding;
	List<ResourceDrone> ResourceDrones;
	public PriorityFlag currentAction = PriorityFlag.FirstToLast;
	public bool isCurrent = false;
	public override void _Ready()
	{
		base._Ready();
	}

	public override void _Process(double delta)
	{
	}

	public override void OnPress(Viewport viewport, InputEvent @event, int shapeIdx)
	{
		base.OnPress(viewport, @event, shapeIdx);
		isCurrent = true;
		
		
	}
}

public enum PriorityFlag
{
	FirstToLast,
	LastToFirst,
	Random
}