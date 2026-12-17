namespace Generations.scripts.unit;

public interface IDamagable
{
    TeamFlag Flag {get;set;}
    void TakeDamage(float damage);
    float MaxHp {get;}
    float Hp {get; }
}