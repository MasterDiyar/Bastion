using Godot;
using System;
using Generations.scripts.buildings;
using Generations.scripts.world;

public partial class Miner : Building, IHasProgress
{
	[Export] private bool IsEnergized = true;
	public override float TotalEnergyConsumption => base.TotalEnergyConsumption * GlobalUpgrades.Instance.MinerEnergyConsumptionModifier;
	ResourceManager _manager;
	World _world;
	public ResourceType Type;
	private float _count;

	public float Progress => _progress/MineTime;
	public float MineTime = 8;
	
	private float _progress = 0;

	public override void _Ready()
	{
		base._Ready();
		
		_manager = ResourceManager.Instance;
		_world = GameManager.Instance.Game.World;
		if (_world.ResourceLayer.TryGetResource(new Vector2I((int)(Position.X / 64f), (int)(Position.Y / 64f)), out ResourceType resource)) {
        	Type = resource;
        }else {
        	GD.PrintErr("Layer not found");
        }
		
		_count = _manager.DefaultOutput[Type];
	}

	public override void _Process(double delta)
	{
		if (IsEnergized) 
			if (PowerSatisfaction <= 0.01f) return;
		_progress += (float)delta;
		if (_progress >= MineTime) 
			OnTimeout();
	}

	private void OnTimeout()
	{
		_progress = 0;

		var count = _count * GlobalUpgrades.Instance.ResourceGainModifier * PowerSatisfaction;
		_manager.AddResource(Type, count);
	}
}
