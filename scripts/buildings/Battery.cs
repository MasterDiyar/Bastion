using Godot;
using Generations.scripts.buildings;

public partial class Battery : Building, IEnergyStorage
{
    [Export] public float CapacityEnergy { get; set; } = 500;
    [Export] public Sprite2D BatteryTexture { get; set; }
    public float StoredEnergy { get; set; } = 0;

    ShaderMaterial _batteryShader;
    int _lastProgress = -1;

    public override void _Ready()
    {
        base._Ready(); 
        _batteryShader = BatteryTexture?.Material as ShaderMaterial;
    }

    public override void _Process(double delta)
    {
        if (_batteryShader == null || CapacityEnergy <= 0) return;

        int progress = Mathf.Clamp((int)(StoredEnergy / CapacityEnergy * 3f), 0, 3);

        if (progress == _lastProgress) return;
        _lastProgress = progress;
        _batteryShader.SetShaderParameter("progress", progress);
    }
}