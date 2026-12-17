using Godot;

namespace Generations.scripts.UI;

public partial class UpgradeButton : Button
{
    public TextureRect TextureRect { get; private set; }

    /// <summary>Какое улучшение сейчас висит на этой кнопке (null — кнопка свободна).</summary>
    public ButtonResource Upgrade { get; private set; }

    public UpgradeButton()
    {
        TextureRect = new TextureRect {
            MouseFilter = MouseFilterEnum.Ignore,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            
        };
        TextureRect.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(TextureRect);
    }

    public void Setup(ButtonResource upgrade)
    {
        Upgrade = upgrade;
        Icon = upgrade.midButtonTexture;
        TextureRect.Texture = upgrade.highButtonTexture;
        TooltipText = upgrade.GetTooltip();
        Visible = true;
    }

    public void Clear()
    {
        Upgrade = null;
        Visible = false;
    }
}