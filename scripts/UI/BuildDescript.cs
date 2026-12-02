using Godot;
using System;
using Generations.scripts.buildings;

public partial class BuildDescript : Control
{
	[Export] public Label NameLabel;
	[Export] public Label DescriptionLabel;


	public void SetText(Building building)
	{
		NameLabel.Text = building.BuildingName;
		DescriptionLabel.Text = building.BuildingDescription;
	}

	public void Clear()
	{
		NameLabel.Text = "";
		DescriptionLabel.Text = "";
	}
	
}
