using Godot;
using System;
using Generations.scripts.buildings;
using Generations.scripts.world;
using Godot.Collections;

public partial class World : Node2D
{
    [Export] public Vector2 CenterPosition = Vector2.Zero;
    [Export] public float CellSize = 64f;
    [Export] public Vector2 GridOffset = new Vector2(32f, 32f);
    [Export] public ResourceLayer ResourceLayer;
    
    [Signal] public delegate void ReCalculateEventHandler(Dictionary<Vector2I, Building> grid);

    public Dictionary<Vector2I, Buildings> IdGrid = new Dictionary<Vector2I, Buildings>();
    public Dictionary<Vector2I, Building> Grid = new Dictionary<Vector2I, Building>();

    public override void _Ready()
    {
        GameManager.Instance.Game.World = this;
        GameManager.Instance.Game.EmitSignal(Game.SignalName.OnEnterWorld);
    }

    public Vector2 SnapToGrid(Vector2 worldPos)
    {
        Vector2 relative = worldPos - CenterPosition - GridOffset;
        int gx = (int)MathF.Floor(relative.X / CellSize);
        int gy = (int)MathF.Floor(relative.Y / CellSize);
        return CenterPosition + new Vector2(gx, gy) * CellSize + GridOffset;
    }

    public bool AddBuilding(Buildings building, Vector2 worldPosition)
    {
        Vector2 relative = worldPosition - CenterPosition - GridOffset;
        Vector2I indexPos = new Vector2I(
            (int)MathF.Floor(relative.X / CellSize)+1,
            (int)MathF.Floor(relative.Y / CellSize)+1
        );

        if (Grid.ContainsKey(indexPos))
            return false;

        if (building == Buildings.MinerV1) {
            if (!ResourceLayer.GridOfResources.ContainsKey(indexPos))
                return false;
        }

        PackedScene scene = GetBuildingScene(building);
        if (scene == null)
            return false;

        IdGrid.Add(indexPos, building);

        Building build = scene.Instantiate<Building>();
        build.Position = CenterPosition + new Vector2(indexPos.X, indexPos.Y) * CellSize;
        AddChild(build);
        
        Grid.Add(indexPos, build);

        EmitSignalReCalculate(Grid);
        return true;
    }

    private PackedScene GetBuildingScene(Buildings building)
    {
        return building switch
        {
            Buildings.CoreM1 => StaticBuilding.CoreM1,
            Buildings.CoreM2 => StaticBuilding.CoreM2,
            Buildings.CoreM3 => StaticBuilding.CoreM3,
            Buildings.Corvux => StaticBuilding.Corvux,
            Buildings.MinerV1 => StaticBuilding.MinerV1,
            Buildings.Furnace => StaticBuilding.Furnace,
            Buildings.SmallBattery => StaticBuilding.SmallBattery,
            Buildings.HugeBattery => StaticBuilding.HugeBattery,
            _ => null
        };
    }
}