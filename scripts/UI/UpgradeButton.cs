using Godot;

namespace Generations.scripts.UI;

public partial class UpgradeButton : Button
{
    public TextureRect TextureRect { get; private set; }
    public TextureRect LockRect { get; private set; }
    public ButtonResource Upgrade { get; private set; }

    public int Level { get; private set; }

    public bool IsLocked { get; private set; }

    public bool IsMaxed => Upgrade != null && Upgrade.IsMaxed(Level);

    private static readonly Color LockedTint = new(0.4f, 0.4f, 0.4f);

    public UpgradeButton()
    {
        Flat = true;
        TextureRect = MakeRect();
        AddChild(TextureRect);

        LockRect = MakeRect();
        LockRect.Visible = false;
        AddChild(LockRect);
    }

    private static TextureRect MakeRect()
    {
        var rect = new TextureRect {
            MouseFilter = MouseFilterEnum.Ignore,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered
        };
        rect.SetAnchorsPreset(LayoutPreset.FullRect);
        return rect;
    }

    public void Setup(ButtonResource upgrade, int level, string lockedTooltip, Texture2D lockTexture)
    {
        Upgrade = upgrade;
        Level = level;
        IsLocked = lockedTooltip != null;

        Icon = upgrade.midButtonTexture;
        TextureRect.Texture = upgrade.highButtonTexture;

        TextureRect.SelfModulate = IsLocked ? LockedTint : Colors.White;
        LockRect.Texture = lockTexture;
        LockRect.Visible = IsLocked && lockTexture != null;

        TooltipText = IsLocked ? lockedTooltip : upgrade.GetTooltip(level);
        Visible = true;
    }

    public void Clear()
    {
        Upgrade = null;
        Level = 0;
        IsLocked = false;
        LockRect.Visible = false;
        Visible = false;
    }
}