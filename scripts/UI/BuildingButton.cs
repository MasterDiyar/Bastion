using Godot;
using System;
using Generations.scripts.buildings;

public partial class BuildingButton : Button
{
	[Export] public Buildings Building;
	[Export] public Texture2D CoreImage;
}
