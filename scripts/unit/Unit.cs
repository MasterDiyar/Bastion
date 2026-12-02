using Godot;

namespace Generations.scripts.unit;

public partial class Unit : CharacterBody2D
{
    [Export] public UnitStats UnitStats;
    [Export] public TeamFlag Flag = TeamFlag.Enemies;
    public float Hp;
    public float Damage;
    public float Speed;
    public float AttackRadius;

    //public List<Weapon> Weapons = [] ;
    public override void _Ready()
    {
        Hp = UnitStats.Hp;
        Damage = UnitStats.Damage;
        Speed = UnitStats.Speed;
        AttackRadius = UnitStats.AttackRadius;
    }

    public virtual void Attack(float angle)
    {
        
    }
}