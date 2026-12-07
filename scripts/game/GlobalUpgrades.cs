using Godot;
using System;
using Generations.scripts.game;

public partial class GlobalUpgrades : Node, IManager
{
	public static GlobalUpgrades Instance;
	public override void _Ready()
	{
		if (Instance == null)
			Instance = this;
		else {
			QueueFree();
			return;
		}
		
	}

	public void Reset()
	{
		
	}
}
