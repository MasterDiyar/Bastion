using Generations.scripts.bullets;
using Godot;

namespace Generations.scripts;

public partial class Weapon : Node2D
{
    [Export] public float Damage;
    [Export] private BulletResource BulletResource;
    [Export] public WeaponResource Resource;
    [Export] public PackedScene BulletScene;
    public override void _Ready()
    {
        Damage = Resource.Damage;
    }

    public void SpawnBullet(float angle, Vector2 position, Node where)
    {
        var bullet = BulletScene.Instantiate<Bullet>();
        bullet.Position = position;
        bullet.Rotation = angle;
        bullet.Resource = BulletResource;
        bullet.Damage = Damage;
        bullet._Ready();
        where.AddChild(bullet);
    }
}