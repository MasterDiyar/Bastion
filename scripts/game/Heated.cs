using Godot;
using System;
using Generations.scripts.buildings;
using Godot.Collections;

public partial class Heated : Node2D
{
	[Export] public Dictionary<Buildings, BuildingUpgradeResource> BuildingUpgrade = new();

	public static Heated Instance;
	public override void _EnterTree()
	{
		base._EnterTree();
		if (Instance == null)
			Instance = this;
		else {
			QueueFree();
		}
	}

}
