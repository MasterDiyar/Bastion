using Godot;
using System.Collections.Generic;
using Generations.scripts.buildings;
using Generations.scripts.world;

public partial class ResourceDrone : Area2D
{
	[Export] public UnitStats Stats;
	[Export] public AnimatedSprite2D droneSprite, smoke1, smoke2;
	[Export] public Node2D Shadow;

	private Vector2 movePos = Vector2.Zero;
	public Vector2 BindPos = Vector2.Zero;
	private float Speed = 200;
	public bool toCore = false, MayFly = true;
	private float stayTime = 0.5f, _time = 0;
	public (ResourceType, float) Carry;

	public Miner Connected {
		get => _currentTargetMiner;
		set => _currentTargetMiner = value;
	}

	private ResourceManager _manager;

	private float _startDistance = 1f;
	private const float ShadowAngle = 2.2143f;
	private const float ShadowMaxOffset = 50f;
	private static readonly Vector2 ShadowTakeoffScale = new(1.2f, 1.2f);
	private static readonly Vector2 ShadowTargetScale = new(0.98f, 0.98f);

	private readonly List<Miner> _miners = new();
	private readonly Dictionary<ResourceType, float> _carryByType = new();
	private Miner _currentTargetMiner;
	private int _minerIndex = 0;
	private int _visitedInRound = 0;

	public int AssignedMinersCount => _miners.Count;

	public void RegisterMiner(Miner miner)
	{
		if (miner == null || _miners.Contains(miner))
			return;
		_miners.Add(miner);

		if (!toCore && _currentTargetMiner == null && movePos == Vector2.Zero)
		{
			_visitedInRound = 0;
			TryMoveToNextMiner();
		}
	}

	public void UnregisterMiner(Miner miner)
	{
		int removedIdx = _miners.IndexOf(miner);
		if (removedIdx < 0)
			return;

		_miners.RemoveAt(removedIdx);
		if (removedIdx < _minerIndex)
			_minerIndex = Mathf.Max(0, _minerIndex - 1);

		if (_currentTargetMiner == miner)
			_currentTargetMiner = null;

		if (_miners.Count > 0 && BindPos == miner.Position)
			BindPos = _miners[0].Position;
	}

	public void AddCarry(ResourceType type, float amount)
	{
		if (amount <= 0f)
			return;

		if (_carryByType.TryGetValue(type, out var existing))
			_carryByType[type] = existing + amount;
		else
			_carryByType[type] = amount;
	}

	public override void _Ready()
	{
		droneSprite.Play("default");
		smoke1.Play("default");
		smoke2.Play("default");
		_manager = ResourceManager.Instance;
		if (BindPos == Vector2.Zero)
			BindPos = GlobalPosition;
		if (Stats != null)
			Speed = Stats.Speed;

		if (!toCore && _miners.Count > 0) {
			_visitedInRound = 0;
			TryMoveToNextMiner();
		}else SearchCore();
		

		ResetShadowLegDistance();
		UpdateShadow(1f);
	}

	public override void _Process(double delta)
	{
		if (!MayFly) {
			_time += (float)delta;
			if (_time >= stayTime) {
				_time = 0;
				MayFly = true;
				ResetShadowLegDistance();
			}
			UpdateShadow(1f);
			return;
		}

		float dist = movePos.DistanceTo(GlobalPosition);
		if (dist >= 10) {
			var angle = (movePos - GlobalPosition).Angle();
			if (droneSprite != null) {
				droneSprite.Rotation = Mathf.LerpAngle(droneSprite.Rotation, angle, 0.2f);
				Position += Vector2.FromAngle(droneSprite.Rotation) * Speed * (float)delta;
			}else {
				Position += Vector2.FromAngle(angle) * Speed * (float)delta;
			}

			float progress = 1f - Mathf.Clamp(dist / Mathf.Max(_startDistance, 0.001f), 0f, 1f);
			UpdateShadow(progress);
		}else {
			MayFly = false;
			UpdateShadow(1f);

			if (toCore) {
				foreach (var (type, amount) in _carryByType)
					_manager.AddResource(type, amount);
				_carryByType.Clear();
				Carry = default;

				toCore = false;
				_visitedInRound = 0;
				if (!TryMoveToNextMiner())
					movePos = BindPos;
			}else {
				if (_currentTargetMiner != null && GodotObject.IsInstanceValid(_currentTargetMiner))
					_currentTargetMiner.CollectByDrone(this);

				if (!TryMoveToNextMiner()) {
					toCore = true;
					SearchCore();
				}
			}
		}
	}

	private bool TryMoveToNextMiner()
	{
		CleanupMiners();
		if (_miners.Count == 0 || _visitedInRound >= _miners.Count) {
			_currentTargetMiner = null;
			return false;
		}

		_minerIndex %= _miners.Count;
		_currentTargetMiner = _miners[_minerIndex++];
		_visitedInRound++;

		movePos = _currentTargetMiner.Position;
		ResetShadowLegDistance();
		return true;
	}

	private void CleanupMiners()
	{
		for (int i = _miners.Count - 1; i >= 0; i--)
		{
			var m = _miners[i];
			if (m == null || !GodotObject.IsInstanceValid(m) || !m.IsInsideTree())
			{
				_miners.RemoveAt(i);
				if (i < _minerIndex)
					_minerIndex = Mathf.Max(0, _minerIndex - 1);
			}
		}
	}

	private void ResetShadowLegDistance()
	{
		_startDistance = Mathf.Max(movePos.DistanceTo(GlobalPosition), 1f);
	}

	private void UpdateShadow(float progress)
	{
		if (Shadow == null)
			return;

		float t = Mathf.Clamp(progress, 0f, 1f);

		if (droneSprite != null)
			Shadow.Rotation = droneSprite.Rotation;

		Shadow.Scale = ShadowTakeoffScale.Lerp(ShadowTargetScale, t);

		Vector2 offsetDir = Vector2.FromAngle(ShadowAngle);
		float currentRadius = Mathf.Lerp(ShadowMaxOffset, 0f, t);

		if (Shadow.GetParent() == this)
		{
			Vector2 basePos = droneSprite != null ? droneSprite.Position : Vector2.Zero;
			Shadow.Position = basePos + offsetDir * currentRadius;
		}
		else
		{
			Vector2 baseGlobalPos = droneSprite != null ? droneSprite.GlobalPosition : GlobalPosition;
			Shadow.GlobalPosition = baseGlobalPos + offsetDir * currentRadius;
		}
	}

	public void SearchCore()
	{	
		bool found = false;
		float bestDist = 0f;

		Vector2I indexPos = new Vector2I((int)movePos.X / 64, (int)movePos.Y / 64), pos = Vector2I.Zero;
		float distance = 0;
		foreach (var (key, val) in GameManager.Instance.Game.World.IdGrid)
		{
			if (val is Buildings.CoreL1 or Buildings.CoreM1 or Buildings.CoreM2 or Buildings.CoreM3)
			{
				if (distance == 0 || distance > indexPos.DistanceTo(key))
				{
					distance = indexPos.DistanceTo(key);
					pos = key;
				}
			}
		}

		movePos = pos * 64;
		ResetShadowLegDistance();
		GD.Print($"[Drone] found={found}, pos={pos}, movePos={movePos}, global={GlobalPosition}");
	}
}