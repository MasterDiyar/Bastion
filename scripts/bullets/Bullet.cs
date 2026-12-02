using Godot;

namespace Generations.scripts.bullets;

public partial class Bullet : Area2D
{
    [Export] public BulletResource Resource;

    public float Speed, Acceleration, Damage = 0;

    public override void _Ready()
    {
        Resource ??= new BulletResource();

        Speed = Resource.InitialSpeed;
        Acceleration = Resource.Acceleration;
        Damage += Resource.Damage;
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        Position += Vector2.FromAngle(Rotation) * Speed * dt;
        Speed += Acceleration * dt;
    }
}