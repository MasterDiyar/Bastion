using Generations.scripts.bullets;
using Godot;

namespace Generations.scripts;

public partial class Weapon : Node2D
{
    public float Damage;
    [Export] protected BulletResource BulletResource;
    [Export] public WeaponResource Resource;
    [Export] public PackedScene BulletScene;
    public Timer AttackTimer;
    protected bool isShooted = false;
    public bool CanFire => !isShooted;
    
    public override void _Ready()
    {
        Damage = Resource.Damage;
        LoadTimer();
    }

    protected void LoadTimer()
    {
        AttackTimer = new Timer();
        AttackTimer.OneShot = true;
        AttackTimer.WaitTime = (Resource.AttackSpeed != 0) ? 1f / Resource.AttackSpeed : 0;
        AddChild(AttackTimer);
        AttackTimer.Timeout += OnTimeout;
    }

    protected void OnTimeout()
    {
        isShooted = false;
    }

    public virtual void Fire(float angle, Vector2 position, Node where)
    {
        if (isShooted) return;
        isShooted = true;
        AttackTimer.Start();
        
        SpawnBullet(angle, position, where);
    }

    public virtual void SpawnBullet(float angle, Vector2 position, Node where)
    {
        var bullet = BulletScene.Instantiate<Bullet>();
        bullet.Position = position;
        bullet.Rotation = angle;
        bullet.Resource = BulletResource;
        bullet.Damage = Damage;
        
        if (where == null || !IsInstanceValid(where))
            GameManager.Instance.Pausable.AddChild(bullet);
        else
            where.AddChild(bullet);
    }
}