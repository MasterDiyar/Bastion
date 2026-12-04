using Godot;
using System;
using Generations.scripts.buildings;

public partial class BuildingButton : Button
{
	[Export] public Buildings Building;
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
