using System.Globalization;
using Godot;

namespace Generations.scripts.UI;

public partial class EnergyUI : OptionButton
{
    public override void _Ready()
    {
        EnergyManager.Instance.StatsUpdated += Start;
        popupMenu = GetPopup();
        CallDeferred(MethodName.LateReady);
    }

    PopupMenu popupMenu;
    void Start(EnergyStats stats)
    {
        popupMenu.SetItemText(0, stats.Balance.ToString(CultureInfo.InvariantCulture));
        popupMenu.SetItemText(1, stats.Consumption.ToString(CultureInfo.InvariantCulture));
        popupMenu.SetItemText(2, stats.Production.ToString(CultureInfo.InvariantCulture));
        popupMenu.SetItemText(3, stats.Stored.ToString(CultureInfo.InvariantCulture));
        popupMenu.SetItemText(4, $"{stats.StoredPercent:F0}%");
    }
    
    public void LateReady()
    {
        GameManager.Instance.Game.OnEnterWorld += () => Visible = true;
    }
}