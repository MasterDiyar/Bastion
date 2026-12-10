using Godot;
using System;
namespace Generations.scripts.unit;

public partial class Krip : Unit
{
	private Vector2 movePos;

	public override void _Ready()
	{
		base._Ready();
		if (GetParent() is World world)
		{
			movePos = world.CenterPosition;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		float dt =  (float)delta;
		var dist = movePos-GlobalPosition ;
		var angle = dist.Angle();
		
		if (dist.Length() < AttackRadius) return;
		Velocity = Vector2.FromAngle(angle) * Speed * dt;
		Rotation = angle;

		MoveAndSlide();
	}

	public override void TakeDamage(float damage)
	{
		Hp -= damage;
		if (Hp <= 0)
		{
			QueueFree();
		}
	}
}
