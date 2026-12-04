using Godot;
using System;
using System.Collections.Generic;
using Generations.scripts.buildings;
using Generations.scripts.unit;

public partial class Shooter : Building
{
	[Export] public float Damage, AttackSpeed, Radius, RotationSpeed;
	[Export] private Area2D shootDistance;
	[Export] private CollisionShape2D collisionShape2D;
	List<Unit> _units = [];
	public override void _Ready()
	{
		shootDistance.BodyEntered += OnDistance;
	}

	private void OnDistance(Node2D body)
	{
		
	}

	public override void _Process(double delta)
	{
		
	}
}
