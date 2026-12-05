using Godot;
using System;
using System.Linq;
using System.Collections.Generic;
using Generations.scripts.buildings;
using Generations.scripts.unit;

public partial class Shooter : Building
{
	public float Damage, AttackSpeed, Radius, RotationSpeed;
	[Export] private Area2D shootDistance;
	[Export] private CollisionShape2D collisionShape2D;
	List<Unit> _units = [], _clearer = [];
	public override void _Ready()
	{
		shootDistance.BodyEntered += OnDistance;
		shootDistance.BodyExited += OnDistanceLeave;
	}

	private void OnDistance(Node2D body)
	{
		if (body is Unit u)
			_units.Add(u);
	}
	
	private void OnDistanceLeave(Node2D body)
	{
		if (body is Unit u)
			_units.Remove(u);
	}
	
	public override void _Process(double delta)
	{
		if (_units.Count == 0) return;
		
		Unit unit = _units[0];
		var distA = GetDist(unit);

		foreach (var u in _units) {
			if (!IsInstanceValid(u)) {
				_clearer.Add(u);
				continue;
			}
			var distB = GetDist(u);
			if (!(distB < distA)) continue;
			distA = distB;
			unit = u;
		}

		if (_clearer.Count != 0) {
			for (int i = _units.Count - 1; i >= 0; i--)
			{
				if (!_clearer.Contains(_units[i])) continue;
				_clearer.Remove(_units[i]);
				_units.RemoveAt(i);
			}
		}

		TryShoot(unit);

	}

	public void TryShoot(Unit unit)
	{
		
	}
	
	float GetDist(Node2D n) => GlobalPosition.DistanceTo(n.GlobalPosition);
}
