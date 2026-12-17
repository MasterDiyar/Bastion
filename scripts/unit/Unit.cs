using Godot;

namespace Generations.scripts.unit;

public partial class Unit : CharacterBody2D, IDamagable
{
    [Export] public UnitStats UnitStats;
    [Export] public TeamFlag Flag {get;set;} = TeamFlag.Enemies;
    public float Hp {get; protected set;}
    
    public float MaxHp {get; private set;}
    public float Damage;
    public float Speed;
    public float AttackRadius;

    //public List<Weapon> Weapons = [] ;
    public override void _Ready()
    {
        MaxHp = UnitStats.Hp;
        Hp = MaxHp;
        Damage = UnitStats.Damage;
        Speed = UnitStats.Speed;
        AttackRadius = UnitStats.AttackRadius;
    }

    public virtual void Attack(float angle)
    {
        
    }

    public virtual void TakeDamage(float damage)
    {
        
    }
}