using Godot;
using System;
using Generations.scripts.buildings;

public partial class BuildDescript : Control
{
	[Export] public Label NameLabel;
	[Export] public Label DescriptionLabel;

	private Building _prevBuilding;

	public void SetText(Building building)
	{
		if (_prevBuilding != null && IsInstanceValid(_prevBuilding)) {
			if (_prevBuilding is Shooter s) {
				s.MayDraw = false;
			}
		}

		_prevBuilding = building;
		if (building == null) {
			Clear();
			return;
		}
		
		NameLabel.Text = building.BuildingName;
		DescriptionLabel.Text = building.BuildingDescription;
	}

	public void Clear()
	{
		NameLabel.Text = "";
		DescriptionLabel.Text = "";
	}
	
}
