using Godot;
using System;

public partial class GameManager : Node
{
	public static GameManager Instance;

	public CanvasLayer UI;
	public Node2D Pausable;
	public Game Game;
	
	
	public override void _Ready()
	{
		if (Instance != null) {
			QueueFree();
			return;
		}

		Instance = this;

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
