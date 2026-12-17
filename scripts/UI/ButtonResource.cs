using System.Text;
using Godot;

[GlobalClass]
public partial class ButtonResource : Resource
{
    /// <summary>По этому Id обработчик сигнала понимает, какое улучшение купили.</summary>
    [Export] public string Id;

    [Export] public Texture2D highButtonTexture;
    [Export] public Texture2D midButtonTexture;
    [Export(PropertyHint.MultilineText)] public string ToolTipText;

    /// <summary>Стоимость улучшения. Можно несколько ресурсов сразу.</summary>
    [Export] public ResourceCost[] Cost = [];

    [Export] public int MaxLevel = 5;
    [Export] public float CostMultiplier = 4f;
    
    [ExportGroup("Guilt")]
    [Export] public string RequiredUpgradeId;

    /// <summary>До какого уровня надо прокачать RequiredUpgradeId.</summary>
    [Export] public int RequiredLevel = 1;
    public bool HasRequirement => !string.IsNullOrEmpty(RequiredUpgradeId);
    
    public bool IsMaxed(int level) => MaxLevel > 0 && level >= MaxLevel;

    /// <summary>Множитель цены для следующей покупки.</summary>
    public float GetCostMultiplier(int level) => Mathf.Pow(CostMultiplier, level);

    
    public static float ScaleAmount(float amount, float multiplier) => Mathf.Ceil(amount * multiplier);

    public string GetLockedTooltip(string requiredName)
    {
        var sb = new StringBuilder();
        sb.Append($"🔒 Закрыто\nНужно: {requiredName ?? RequiredUpgradeId} - уровень {RequiredLevel}");
        if (!string.IsNullOrEmpty(ToolTipText))
            sb.Append($"\n\n{ToolTipText}");
        return sb.ToString();
    }
    
    public string GetTooltip(int level)
    {
        var sb = new StringBuilder(ToolTipText ?? "");

        sb.Append(MaxLevel > 0
            ? $"\n\nУровень: {level}/{MaxLevel}"
            : $"\n\nУровень: {level}");

        if (IsMaxed(level)) {
            sb.Append("\nМаксимальный уровень");
            return sb.ToString();
        }

        if (Cost is { Length: > 0 }) {
            float mult = GetCostMultiplier(level);
            sb.Append("\nСтоимость:");
            foreach (var c in Cost) {
                if (c == null) continue;
                sb.Append($"\n  {c.Type}: {ScaleAmount(c.Amount, mult):0}");
            }
        }
        return sb.ToString();
    }
}