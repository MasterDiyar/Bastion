using Godot;

[GlobalClass]
public partial class BulletResource : Resource
{
    [Export] public float InitialSpeed = 10;
    [Export] public float Acceleration = 0;
    [Export] public float Damage = 1;

}