using Godot;
using System.Collections.Generic;
using Generations.scripts;
using Generations.scripts.buildings;
using Generations.scripts.unit;

public partial class Shooter : Building
{
	[Export] public float Damage, AttackSpeed, Radius = 200f, RotationSpeed = 3.1415f;
	[Export] protected Area2D shootDistance;
	[Export] protected CollisionShape2D collisionShape2D;
	[Export] protected Sprite2D head;
	[Export] protected Weapon weapon;
	[Export] public Node2D ShootPointSpawn;

	private readonly List<Unit> _units = [];
	private Unit _currentTarget;

	private bool _mayDraw = false;

	public bool MayDraw {
		get => _mayDraw;
		set {
			if (_mayDraw == value) return;
			_mayDraw = value;
			QueueRedraw();
		}
	}

	public override void _Ready()
	{
		base._Ready();
		shootDistance.BodyEntered += OnDistance;
		shootDistance.BodyExited += OnDistanceLeave;
		var circ = collisionShape2D.Shape as CircleShape2D;
		circ.Radius = Radius;
	}

	private void OnDistance(Node2D body)
	{
		if (body is Unit u && !_units.Contains(u))
			_units.Add(u);
	}

	private void OnDistanceLeave(Node2D body)
	{
		if (body is not Unit u) return;
		_units.Remove(u);
		if (_currentTarget == u)
			_currentTarget = null;
	}

	public override void _Process(double delta)
	{
		float dt = (float)delta;
		if (!IsTargetValid(_currentTarget))
			_currentTarget = FindNearestValidUnit();
		
		if (_currentTarget == null) {
			head.Offset = Vector2.Zero;
			return;
		}

		float targetAngle = (-GlobalPosition+_currentTarget.GlobalPosition).Angle();
		head.GlobalRotation = Mathf.RotateToward(head.GlobalRotation, targetAngle, RotationSpeed * dt);
		float fireAngle = head != null ? head.GlobalRotation : targetAngle;
		
		if (head.Offset.X < 0) head.Offset += Vector2.Right*3*dt;
		else if (head.Offset.X > 0) head.Offset = Vector2.Zero;
		
		TryShoot(fireAngle);
	}

	private bool IsTargetValid(Unit u)
	{
		if (u == null || !IsInstanceValid(u) || !u.IsInsideTree())
			return false;

		if (Radius > 0f && GetDist(u) > Radius)
			return false;

		return true;
	}

	private Unit FindNearestValidUnit()
	{
		Unit best = null;
		float bestDist = float.MaxValue;

		for (int i = _units.Count - 1; i >= 0; i--) {
			var u = _units[i];
			if (u == null || !IsInstanceValid(u) || !u.IsInsideTree()) {
				_units.RemoveAt(i);
				continue;
			}

			float dist = GetDist(u);
			if (Radius > 0f && dist > Radius)
				continue;

			if (dist < bestDist) {
				bestDist = dist;
				best = u;
			}
		}

		return best;
	}

	public void TryShoot(float angle)
	{
		if (weapon.CanFire) {
			head.Offset = Vector2.Left * 3;
		}
		weapon.Fire(angle, ShootPointSpawn.GlobalPosition, GetParent<Node2D>());
	}

	private float GetDist(Node2D n) => GlobalPosition.DistanceTo(n.GlobalPosition);

	public override void OnPress(Viewport viewport, InputEvent @event, int shapeIdx)
	{
		base.OnPress(viewport, @event, shapeIdx);
		MayDraw = true;
	}

	public override void _Draw()
	{
		if (!MayDraw || Radius <= 0f) return;

		Color fillColor = new Color(0.2f, 0.8f, 1.0f, 0.10f);
		Color lineColor = new Color(0.2f, 0.8f, 1.0f, 0.75f);

		DrawCircle(Vector2.Zero, Radius, fillColor);
		DrawArc(Vector2.Zero, Radius, 0f, Mathf.Tau, 64, lineColor, 2.0f, true);
	}
	
}