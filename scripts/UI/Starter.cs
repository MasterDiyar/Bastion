using Godot;
using System;
using Generations.scripts.buildings;

public partial class Starter : Control
{
	[Export] public OptionButton LevelPicker;
	[Export] public Button StartButton;
	int pickedLevel = 0;
	[Export] public PackedScene World1;
	public override void _Ready()
	{
		StartButton.Pressed += StartButtonOnPressed;
	}

	private void StartButtonOnPressed()
	{
		World world;
		switch (LevelPicker.Selected)
		{
			case 0:
				world = World1.Instantiate<World>();
				GameManager.Instance.Pausable.AddChild(world);
				world.AddBuilding(Buildings.CoreM1, Vector2.Zero);
				break;
			case 1:
				world = World1.Instantiate<World>();
				GameManager.Instance.Pausable.AddChild(world);
				world.AddBuilding(Buildings.CoreM1, Vector2.One * 256);
				break;
		}
		
		QueueFree();
	}

	

}
