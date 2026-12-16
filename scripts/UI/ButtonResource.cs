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

    /// <summary>Описание + стоимость, для подсказки на кнопке.</summary>
    public string GetTooltip()
    {
        var sb = new StringBuilder(ToolTipText ?? "");
        if (Cost is { Length: > 0 }) {
            sb.Append("\n\nСтоимость:");
            foreach (var c in Cost) {
                if (c == null) continue;
                sb.Append($"\n  {c.Type}: {c.Amount:0.#}");
            }
        }
        return sb.ToString();
    }
}