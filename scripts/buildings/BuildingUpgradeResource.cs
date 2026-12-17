using Godot;

[GlobalClass]
public partial class BuildingUpgradeResource : Resource
{
    [Export] public ButtonResource[] Upgrades = [];
}