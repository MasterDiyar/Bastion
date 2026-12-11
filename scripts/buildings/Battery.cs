using Godot;
using Generations.scripts.buildings;
 
public partial class Battery : Building, IEnergyStorage
{
    [Export] public float CapacityEnergy { get; set; } = 500;
    public float StoredEnergy { get; set; } = 0;
}