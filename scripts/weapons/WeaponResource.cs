using Godot;

[GlobalClass]
public partial class WeaponResource : Resource
{
    [Export] public float 
        Damage = 10,
        AttackSpeed = 1,
        Radius = 30, 
        RotationSpeed = 3.1415f;
}