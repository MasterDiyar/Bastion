using Godot;
using System;

public partial class Starter : Control
{
	[Export] public OptionButton LevelPicker;
	[Export] public Button StartButton;
	int pickedLevel = 0;
	[Export] public PackedScene World1;
	[Export] public PackedScene CoreM1;
	public override void _Ready()
	{
		StartButton.Pressed += StartButtonOnPressed;
	}

	private void StartButtonOnPressed()
	{
		Node2D world;
		switch (LevelPicker.Selected)
		{
			case 0:
				world = World1.Instantiate<Node2D>();
				GameManager.Instance.Pausable.AddChild(world);
				world.AddChild(CoreM1.Instantiate());
				break;
			case 1:
				world = World1.Instantiate<Node2D>();
				GameManager.Instance.Pausable.AddChild(world);
				world.AddChild(CoreM1.Instantiate());
				break;
		}
		
		QueueFree();
	}

	

}
