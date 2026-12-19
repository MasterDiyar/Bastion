using Godot;
namespace Generations.scripts.buildings;

public static class StaticBuilding
{
    public static PackedScene CoreM1 = GD.Load<PackedScene>("res://scenes/building/core.tscn");
    public static PackedScene CoreM2;
    public static PackedScene CoreM3; 
    public static PackedScene Corvux =  GD.Load<PackedScene>("res://scenes/building/shooter.tscn");
    public static PackedScene MinerV1 = GD.Load<PackedScene>("res://scenes/building/miner_v1.tscn");
    public static PackedScene Furnace = GD.Load<PackedScene>("res://scenes/building/furnace.tscn");
    public static PackedScene SmallBattery = GD.Load<PackedScene>("res://scenes/building/battary.tscn");
    public static PackedScene HugeBattery = GD.Load<PackedScene>("res://scenes/building/battary.tscn");
    public static PackedScene Drone = GD.Load<PackedScene>("res://scenes/units/resource_drone.tscn");
}