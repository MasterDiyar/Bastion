using System.Globalization;
using Godot;

namespace Generations.scripts.UI;

/// <summary>
/// Кнопка с краткой энергией (+12/с). По нажатию открывает панель с полной статистикой.
/// Наведи мышь на строку — увидишь подсказку, что она значит.
/// </summary>
public partial class EnergyUI : Button
{
    /// <summary>Панель, которая открывается по кнопке (например PanelContainer). По умолчанию скрыта.</summary>
    [Export] public Control Panel;

    /// <summary>Контейнер внутри панели, куда скрипт сам добавит строки (VBoxContainer).</summary>
    [Export] public VBoxContainer StatsContainer;

    [Export] public Color NormalColor = Colors.White;
    [Export] public Color DeficitColor = new(1f, 0.35f, 0.3f);

    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    private Label _balance, _production, _consumption, _stored, _satisfaction;

    public override void _Ready()
    {
        ToggleMode = true;
        Toggled += OnToggled;

        if (Panel != null) Panel.Visible = false;

        _balance = AddStat("Баланс энергии в секунду: производство минус потребление.\n" +
                           "Плюс — излишек идёт в батареи, минус — тратится запас из батарей.");
        _production = AddStat("Сколько энергии в секунду дают все источники:\n" +
                              "ядро, печи и другие генераторы.");
        _consumption = AddStat("Сколько энергии в секунду требуют все работающие здания.");
        _stored = AddStat("Энергия в батареях и ядре / их общая ёмкость.\n" +
                          "Когда производства не хватает, расход идёт отсюда.");
        _satisfaction = AddStat("Какую долю нужной энергии здания реально получают.\n" +
                                "Ниже 100% — здания работают медленнее (майнеры добывают меньше).");

        EnergyManager.Instance.StatsUpdated += OnStatsUpdated;
        OnStatsUpdated(EnergyManager.Instance.Stats); // сразу заполнить, не ждать первого тика

        CallDeferred(MethodName.LateReady);
    }

    public override void _ExitTree()
    {
        // C#-события сами не отписываются — иначе после смены сцены будет вызов у удалённого узла
        if (EnergyManager.Instance != null)
            EnergyManager.Instance.StatsUpdated -= OnStatsUpdated;
        if (GameManager.Instance?.Game != null)
            GameManager.Instance.Game.OnEnterWorld -= OnEnterWorld;
    }

    private void LateReady()
    {
        // Метод, а не лямбда: лямбду потом не отписать
        GameManager.Instance.Game.OnEnterWorld += OnEnterWorld;
    }

    private void OnEnterWorld() => Visible = true;

    private void OnToggled(bool pressed)
    {
        if (Panel != null) Panel.Visible = pressed;
    }

    /// <summary>Создаёт строку статистики с подсказкой.</summary>
    private Label AddStat(string tooltip)
    {
        var label = new Label {
            TooltipText = tooltip,
            // У Label по умолчанию MouseFilter = Ignore, и подсказка не показывается
            MouseFilter = MouseFilterEnum.Stop
        };
        StatsContainer?.AddChild(label);
        return label;
    }

    private void OnStatsUpdated(EnergyStats s)
    {
        string balance = (s.Balance >= 0 ? "+" : "") + s.Balance.ToString("F1", Inv);

        Text = $"{balance}/с";
        Modulate = s.InDeficit || s.Balance < 0 ? DeficitColor : NormalColor;

        _balance.Text = $"Баланс: {balance}/с";
        _balance.Modulate = s.Balance < 0 ? DeficitColor : NormalColor;

        _production.Text = $"Производство: {s.Production:FO}/с";
        _consumption.Text = $"Потребление: {s.Consumption:FO}/с";

        _stored.Text = $"Запас: {s.Stored:FO} / {s.Capacity:FO} " +
                       $"({(s.StoredPercent * 100f):FO}%)";

        _satisfaction.Text = $"Обеспечение: {(s.Satisfaction * 100f):FO}%";
        _satisfaction.Modulate = s.InDeficit ? DeficitColor : NormalColor;
    }
}