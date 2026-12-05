using Godot;

[GlobalClass]
public partial class BulletResource : Resource
{
    [Export] public float InitialSpeed = 10;
    [Export] public float Acceleration = 0;
    [Export] public float Damage = 1;
    [Export] public float LifeTime = 1;
    [Export] public float Pierce = 1;
    [Export] public float AngularSpeed = 0;

}