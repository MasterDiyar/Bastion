using Generations.scripts.unit;
using Godot;

namespace Generations.scripts.buildings;

public partial class Building : StaticBody2D, IDamagable
{
    [Export] public BuildingStats Stats;
    [Export] public TeamFlag Flag{get;set;}
    [Export] public Buildings BuildingFlag;

    [Export] public string BuildingName;
    [Export] public string BuildingDescription;

    [Export] public int PopAdd;
    [Export] public float EnergyConsumptionRate;
    [Export] public float EnergyProductionRate;
    [Export] public Color Diode = Colors.White;

    [Export] public int PopToWork;
    [Export] public int PopOnWork = 0;
    
    public virtual float TotalEnergyConsumption => EnergyConsumptionRate * GlobalUpgrades.Instance.TotalEnergyConsumptionModifier;

    public bool IsWorking = true;
    private bool _textSetted = false;

    public override void _Ready()
    {
        BuildingName = Stats.BuildingName;
        BuildingDescription = Stats.BuildingDescription;
        PopAdd = Stats.PopAdd;
        EnergyProductionRate = Stats.EnergyProductionRate;
        EnergyConsumptionRate = Stats.EnergyConsumptionRate;
        Diode = Stats.Diode;
        PopToWork = Stats.PopToWork;
        InputPickable = true;
    
        foreach (var child in GetChildren()) {
            if (!child.IsInGroup("base") || child is not Node2D c) continue;
            if (c.Material is ShaderMaterial s)
                s.SetShaderParameter("color", Diode);

        }
    }

    public override void _InputEvent(Viewport viewport, InputEvent @event, int shapeIdx)
    {
        if (@event.IsActionPressed("lm"))
        {
            OnPress(viewport, @event, shapeIdx);
        }
    }

    public virtual void OnPress(Viewport viewport, InputEvent @event, int shapeIdx)
    {
        _textSetted = true;
        GameManager.Instance.Game.B_UI.SetText(this);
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

    public virtual void TakeDamage(float damage)
    {
        
    }
}