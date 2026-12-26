using Godot;
using System;
using System.Collections.Generic;
using Generations.scripts.buildings;

public partial class DroneUi : ColorRect
{
	public DroneControllerBuilding dcb;
	[Export] public Button CreateDrone, MoreInput, MoreOutput;
	[Export] public Label Text;
	public List<Building> Ins, Outs;
	int maxIn=2, maxOut=2;
	public override void _Ready()
	{
	}

	public void Select(DroneControllerBuilding drcb)
	{
		Clear();
		
		if (!IsInstanceValid(drcb)) return;
		dcb = drcb;
		dcb.TreeExiting += Clear;
		maxIn = dcb.MaxInCount;
		maxOut = dcb.MaxOutCount;
		
		
	}

	private void Clear()
	{
		dcb = null;
		Visible = false;
		maxIn = 3;
		maxOut = 3;
	}
	
	
}
