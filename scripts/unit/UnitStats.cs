using Godot;

[GlobalClass]
public partial class UnitStats : CharacterBody2D
{
    [Export] public float Hp;
    [Export] public float Damage;
    [Export] public float Speed;
    [Export] public float AttackRadius;
}