using Godot;
using System;
using Generations.scripts.buildings;
using Generations.scripts.world;

public partial class Miner : Building, IHasProgress, IHasOutput
{
	[Export] private bool IsEnergized = true;
	public override float TotalEnergyConsumption => base.TotalEnergyConsumption * GlobalUpgrades.Instance.MinerEnergyConsumptionModifier;
	ResourceManager _manager;
	World _world;
	public ResourceType Type;
	private float _count, _mined;
	ResourceDrone _drone;

	public bool CanTake(ResourceType type, float amount)
	{
		return _mined > 0;
	}

	public void Take(ResourceType type, float amount)
	{
		//TODO this
	}

	public float Progress => _progress/MineTime;
	public float MineTime = 8;
	
	private float _progress = 0;

	public override void _Ready()
	{
		base._Ready();
		_manager = ResourceManager.Instance;

		_world = GameManager.Instance.Game.World;
		if (_world.ResourceLayer.TryGetResource(new Vector2I((int)(Position.X / 64f), (int)(Position.Y / 64f)), out ResourceType resource))
			Type = resource;
		else
			GD.PrintErr("Layer not found");

		_count = _manager.DefaultOutput[Type];
		_drone = MinerDroneRegistry.AttachOrCreate(this, _world);
	}

	public override void _ExitTree()
	{
		MinerDroneRegistry.Detach(this, _drone);
		base._ExitTree();
	}

	public void CollectByDrone(ResourceDrone drone)
	{
		if (_mined <= 0f) return;
		drone.AddCarry(Type, _mined);
		_mined = 0f;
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
		if(_mined >= GlobalUpgrades.Instance.MinerMaxCapacityModifier * _count) return;
		_mined += _count * GlobalUpgrades.Instance.ResourceGainModifier * PowerSatisfaction;
	}
}
