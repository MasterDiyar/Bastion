using Godot;
using System;

public partial class GameManager : Node
{
	public static GameManager Instance;

	public CanvasLayer UI;
	public Node2D Pausable;
	public Game Game;
	public MainCam Camera;
	
	
	public override void _EnterTree()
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
	
	public void AssembleCam(MainCam camera)
	{
		Camera = camera;
		EmitSignalCameraAssigned(Camera);
	}
	
	[Signal] public delegate void CameraAssignedEventHandler(MainCam camera);
}
