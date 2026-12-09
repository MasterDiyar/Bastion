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
		People.TooltipText = $"Total population: {PeopleCount}\nAt work: {AtWorkCount}";
		CallDeferred(MethodName.LateReady);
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
