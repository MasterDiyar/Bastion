using Godot;
using System;
using Generations.scripts.world;

public partial class ResouceUi : Control
{
	[Export] private Button Coal, Silicon, Copper, Iron, Processors, People, Steel, Wood, Food;
	float CoalCount, SiliconCount, CopperCount, IronCount, ProcessorCount, PeopleCount, AtWorkCount, SteelCount, WoodCount, FoodCount;
	
	public ResourceManager Manager { get; set; }
	public override void _Ready()
	{
		Manager = ResourceManager.Instance;
		Manager.HumanChanged += (total, work) =>
		{
			PeopleCount = total;
			AtWorkCount = work;
			People.Text = $": {PeopleCount-AtWorkCount}";
			People.TooltipText = $"Total population: {PeopleCount}\nAt work: {AtWorkCount}";
		};
		Manager.ResourceChanged += ChangeItemCount;
		Manager.ResourceReset += Reset;
		People.TooltipText = $"Total population: {PeopleCount}\nAt work: {AtWorkCount}";
		CallDeferred(MethodName.LateReady);
	}

	private void Reset()
	{ 
		CoalCount=0;
		SiliconCount = 0;
		CopperCount = 0;
		IronCount = 0;
		ProcessorCount = 0;
		PeopleCount = 0;
		AtWorkCount = 0;
		SteelCount = 0;
		WoodCount = 0;
		FoodCount=0;
		Coal.Text = $": {CoalCount}";
		Silicon.Text = $": {SiliconCount}";
		Copper.Text = $": {CopperCount}";
		Iron.Text = $": {IronCount}";
		Wood.Text = $": {WoodCount}";
		Food.Text = $": {FoodCount}";
		Processors.Text = $": {ProcessorCount}";
		People.Text = $": {PeopleCount}";
		Steel.Text = $": {SteelCount}";
	}
	
	public void LateReady()
	{
		GameManager.Instance.Game.OnEnterWorld += () => Visible = true;
	}

	public override void _Process(double delta)
	{
	}

	public void ChangeItemCount(ResourceType type, float value)
	{
		switch (type)
		{
			case ResourceType.Coal:
				CoalCount =  value;
				Coal.Text = $": {CoalCount}";
				break;
			case ResourceType.Silicon:
				SiliconCount = value;
				Silicon.Text = $": {SiliconCount}";
				break;
			case ResourceType.Copper:
				CopperCount = value;
				Copper.Text = $": {CopperCount}";
				break;
			case ResourceType.Iron:
				IronCount = value;
				Iron.Text = $": {IronCount}";
				break;
			case ResourceType.Processors:
				ProcessorCount =  value;
				Processors.Text = $": {ProcessorCount}";
				break;
			case ResourceType.Steel:
				SteelCount =   value;
				Steel.Text = $": {SteelCount}";
				break;
			case ResourceType.Wood:
				WoodCount =  value;
				Wood.Text = $": {WoodCount}";
				break;
			case ResourceType.Food:
				FoodCount =  value;
				Food.Text = $": {FoodCount}";
				break;
		}
	}
	
	
}
