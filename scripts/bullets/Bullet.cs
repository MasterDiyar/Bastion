using Generations.scripts.unit;
using Godot;

namespace Generations.scripts.bullets;

public partial class Bullet : Area2D
{
    public TeamFlag flag;
    [Export] public BulletResource Resource;

    public float Speed, Acceleration, Damage = 0, AngularSpeed, LifeTime, Pierce;

    public override void _Ready()
    {
        Resource ??= new BulletResource();

        Speed = Resource.InitialSpeed;
        Acceleration = Resource.Acceleration;
        Damage += Resource.Damage;
        AngularSpeed = Resource.AngularSpeed;
        LifeTime = Resource.LifeTime;
        Pierce = Resource.Pierce;
        
        BodyEntered += OnHit;
    }

    private void OnHit(Node2D body)
    {
        if (body is IDamagable damagable)
        {
            if (damagable.Flag == flag) return;
            damagable.TakeDamage(Damage);
            LifeTime -= Pierce;
        }
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        Position += Vector2.FromAngle(Rotation) * Speed * dt;
        Rotation += AngularSpeed * dt;
        LifeTime -= dt;
        Speed += Acceleration * dt;
        
        if (LifeTime <= 0)
            OnDie();
    }

    public virtual void OnDie()
    {
        QueueFree();
    }
}