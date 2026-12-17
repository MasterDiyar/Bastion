using System.Collections.Generic;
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

    public float MaxHp { get; private set; }
    public float Hp { get; private set; }
    public float HpRatio => MaxHp > 0 ? Hp / MaxHp : 0f;
    private float _shield;
    /// <summary>Доля поглощаемого урона: 0 — нет защиты, 0.25 — режет 25% урона.</summary>
    public float Shield
    {
        get => _shield;
        set
        {
            float clamped = Mathf.Clamp(value, 0f, MaxShield);
            if (Mathf.IsEqualApprox(clamped, _shield)) return;
            _shield = clamped;
            EmitSignalShieldChanged(_shield);
        }
    }
    
    public virtual BuildingUpgradeResource Upgrades => Stats?.Upgrades;
    private readonly Dictionary<string, int> _upgradeLevels = new();
    
    public int GetUpgradeLevel(ButtonResource upgrade) =>
        upgrade?.Id != null ? _upgradeLevels.GetValueOrDefault(upgrade.Id) : 0;
    
    public bool IsUpgradeUnlocked(ButtonResource upgrade)
    {
        if (upgrade == null || !upgrade.HasRequirement) return true;
        return _upgradeLevels.GetValueOrDefault(upgrade.RequiredUpgradeId) >= upgrade.RequiredLevel;
    }
    
    public int IncreaseUpgradeLevel(ButtonResource upgrade)
    {
        if (string.IsNullOrEmpty(upgrade?.Id)) {
            GD.PushWarning($"У улучшения нет Id ({upgrade?.ResourcePath}) - уровень не сохранится");
            return 0;
        }
        int level = GetUpgradeLevel(upgrade) + 1;
        _upgradeLevels[upgrade.Id] = level;
        return level;
    }
    
    public const float MaxShield = 0.9f;
    public const float MinDamage = 1f;
    
    public virtual float TotalEnergyConsumption => EnergyConsumptionRate * GlobalUpgrades.Instance.TotalEnergyConsumptionModifier;
    
    /// <summary>Сколько энергии в секунду здание хочет прямо сейчас. Менеджер читает это каждый тик.</summary>
    public virtual float EnergyDemand => IsWorking ? TotalEnergyConsumption : 0f;

    /// <summary>0..1 — сколько энергии реально получило здание. Выставляет EnergyManager.</summary>
    public float PowerSatisfaction { get; set; } = 1f;
    public bool IsPowered => PowerSatisfaction > 0.999f;

    public bool IsWorking = true, IsDead = false;

    public override void _Ready()
    {
        BuildingName = Stats.BuildingName;
        BuildingDescription = Stats.BuildingDescription;
        PopAdd = Stats.PopAdd;
        EnergyProductionRate = Stats.EnergyProductionRate;
        EnergyConsumptionRate = Stats.EnergyConsumptionRate;
        Diode = Stats.Diode;
        PopToWork = Stats.PopToWork;
        MaxHp = Stats.Hp;
        Hp = Stats.Hp;
        InputPickable = true;
    
        foreach (var child in GetChildren()) {
            if (!child.IsInGroup("base") || child is not Node2D c) continue;
            if (c.Material is ShaderMaterial s)
                s.SetShaderParameter("color", Diode);

        }
        EnergyManager.Instance?.Register(this);
    }
    
    public override void _ExitTree()
    {
        EnergyManager.Instance?.Unregister(this);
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
        GameManager.Instance.Game.BuildingPanel.Select(this);
    }

    public virtual void TakeDamage(float damage)
    {
        if (IsDead || damage <= 0f) return;

        // Процентная защита + минимальный урон.
        // Min(MinDamage, damage): слабый удар (0.3) не превращается в 1.
        float final = Mathf.Max(damage * (1f - Shield), Mathf.Min(MinDamage, damage));
        SetHp(Hp - final);

        if (Hp <= 0f)
            OnDeathFunc();
    }

    public virtual void Regenerate(float amount)
    {
        if (IsDead || amount <= 0f || Hp >= MaxHp) return;

        SetHp(Hp + amount);
        if (Hp >= MaxHp)
            EmitSignalOnRegenerated(); // восстановилось полностью
    }

    /// <summary>Изменить максимум HP (например, улучшением).</summary>
    public void SetMaxHp(float value, bool keepRatio = true)
    {
        float ratio = HpRatio;
        MaxHp = Mathf.Max(value, 1f);
        SetHp(keepRatio ? MaxHp * ratio : Hp);
    }

    private void SetHp(float value)
    {
        Hp = Mathf.Clamp(value, 0f, MaxHp);
        EmitSignalHealthChanged(Hp, MaxHp);
    }

    public virtual void OnDeathFunc()
    {
        IsDead = true;
        EmitSignalOnDeath();
        QueueFree();
    }
    
    [Signal] public delegate void OnDeathEventHandler();
    [Signal] public delegate void OnRegeneratedEventHandler();
    [Signal] public delegate void HealthChangedEventHandler(float hp, float maxHp);
    [Signal] public delegate void ShieldChangedEventHandler(float shield);
    
}