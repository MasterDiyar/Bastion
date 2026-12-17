using Godot;

[GlobalClass]
public partial class BuildingStats : Resource
{
    [Export] public string BuildingName;
    [Export] public string BuildingDescription;

    [Export] public int PopAdd;
    [Export] public float EnergyConsumptionRate;
    [Export] public float EnergyProductionRate;
    [Export] public float Hp;
    
    [Export] public int PopToWork;
    
    [Export] public Color Diode = Colors.White;
    
    [Export] public BuildingUpgradeResource Upgrades;
}