using Godot;
using System;
using Generations.scripts.buildings;
using Generations.scripts.world;

public partial class Miner : Building
{
	public override float TotalEnergyConsumption => base.TotalEnergyConsumption * GlobalUpgrades.Instance.MinerEnergyConsumptionModifier;
	[Export] private Timer MineTimer;
	ResourceManager _manager;
	World _world;
	public ResourceType Type;
	private float _count;

	public override void _Ready()
	{
		base._Ready();
		
		
		MineTimer.Timeout += OnTimeout;
		MineTimer.WaitTime = 8;
		MineTimer.Start();
		
		_manager = ResourceManager.Instance;
		_world = GameManager.Instance.Game.World;
		if (_world.ResourceLayer.TryGetResource(new Vector2I((int)(Position.X / 64f), (int)(Position.Y / 64f)), out ResourceType resource)) {
        	Type = resource;
        }else {
        	GD.PrintErr("Layer not found");
        }
		
		_count = _manager.DefaultOutput[Type];
	}

	private void OnTimeout()
	{
		if (PowerSatisfaction <= 0.01f) return;

		var count = _count * GlobalUpgrades.Instance.ResourceGainModifier * PowerSatisfaction;
		_manager.AddResource(Type, count);
	}
}
