using Godot;

namespace Generations.scripts.buildings;

public partial class Building : StaticBody2D
{
    [Export] public BuildingStats Stats;

    [Export] public string BuildingName;
    [Export] public string BuildingDescription;

    [Export] public int PopAdd;
    [Export] public float EnergyConsumptionRate;
    [Export] public float EnergyProductionRate;
    [Export] public Color Diode = Colors.White;


    private bool _textSetted = false;

    public override void _Ready()
    {
        BuildingName = Stats.BuildingName;
        BuildingDescription = Stats.BuildingDescription;
        PopAdd = Stats.PopAdd;
        EnergyProductionRate = Stats.EnergyProductionRate;
        EnergyConsumptionRate = Stats.EnergyConsumptionRate;
        Diode = Stats.Diode;
        
        InputPickable = true;
    
        foreach (var child in GetChildren()) {
            if (!child.IsInGroup("base") || child is not Node2D c) continue;
            if (c.Material is ShaderMaterial s)
                s.SetShaderParameter("color", Diode);

        }
    }

    public override void _InputEvent(Viewport viewport, InputEvent @event, int shapeIdx)
    {
        if (@event is InputEventMouseButton { Pressed: true })
        {
            _textSetted = true;
            GameManager.Instance.Game.B_UI.SetText(this);
        }
    }

    public override void _MouseExit()
    {
        if (_textSetted)
            GameManager.Instance.Game.B_UI.Clear();
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
    }
}