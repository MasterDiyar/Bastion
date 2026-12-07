using Godot;
using System;
using Generations.scripts.game;

public partial class ResourceManager : Node, IManager
{
	public static ResourceManager Instance;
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
