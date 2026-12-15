
using Godot;

[GlobalClass]
public partial class BuildingUpgradeResource : Resource
{
    [Export] public int ButtonAmount;
    [Export] public ButtonResource[] resource;
}