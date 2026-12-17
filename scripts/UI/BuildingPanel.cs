using Godot;
using System.Collections.Generic;
using Generations.scripts.buildings;
using Generations.scripts.UI;
using Generations.scripts.world;

public partial class BuildingPanel : Control
{
	/// <summary>Улучшение куплено: ресурсы уже списаны.</summary>
	[Signal] public delegate void UpgradePurchasedEventHandler(Building building, ButtonResource upgrade);

	/// <summary>Нажали, но ресурсов не хватило.</summary>
	[Signal] public delegate void UpgradeFailedEventHandler(Building building, ButtonResource upgrade);

	/// <summary>Выбрали другое здание или сняли выбор (building может быть null).</summary>
	[Signal] public delegate void SelectionChangedEventHandler(Building building);

	[ExportGroup("Description")]
	[Export] public Label NameLabel;
	[Export] public Label DescriptionLabel;

	[ExportGroup("Upgrades")]
	[Export] public Container ButtonContainer;
	[Export] public int InitialButtons = 5;

	/// <summary>Прятать всю панель, когда ничего не выбрано.</summary>
	[ExportGroup("")]
	[Export] public bool HideWhenEmpty = true;

	public Building Selected { get; private set; }

	private readonly List<UpgradeButton> _buttons = [];

	public override void _Ready()
	{
		for (int i = 0; i < InitialButtons; i++)
			CreateButton().Clear();

		ResourceManager.Instance.ResourceChanged += OnResourceChanged;
		Deselect();
	}

	public override void _ExitTree()
	{
		if (ResourceManager.Instance != null)
			ResourceManager.Instance.ResourceChanged -= OnResourceChanged;
		UnhookSelected();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (Selected != null && @event.IsActionPressed("ui_cancel")) {
			Deselect();
			GetViewport().SetInputAsHandled();
		}
	}

	public void Select(Building building)
	{
		if (building == null || !IsInstanceValid(building)) {
			Deselect();
			return;
		}
		if (building == Selected) return;

		UnhookSelected();
		Selected = building;
		Selected.TreeExiting += OnSelectedExiting;

		NameLabel.Text = building.BuildingName;
		DescriptionLabel.Text = building.BuildingDescription;
		ShowUpgrades(building.Upgrades);

		if (HideWhenEmpty) Visible = true;
		EmitSignalSelectionChanged(building);
	}

	public void Deselect()
	{
		UnhookSelected();
		Selected = null;

		NameLabel.Text = "";
		DescriptionLabel.Text = "";
		ShowUpgrades(null);

		if (HideWhenEmpty) Visible = false;
		EmitSignalSelectionChanged(null);
	}

	private void UnhookSelected()
	{
		if (Selected == null || !IsInstanceValid(Selected)) return;

		Selected.TreeExiting -= OnSelectedExiting;

		if (Selected is Shooter s)
			s.MayDraw = false;
	}

	private void OnSelectedExiting() => Deselect();

	private void ShowUpgrades(BuildingUpgradeResource upgrades)
	{
		var list = upgrades?.Upgrades ?? [];

		while (_buttons.Count < list.Length)
			CreateButton();

		for (int i = 0; i < _buttons.Count; i++) {
			if (i < list.Length && list[i] != null) _buttons[i].Setup(list[i]);
			else _buttons[i].Clear();
		}

		RefreshAffordable();
	}

	private UpgradeButton CreateButton()
	{
		var button = new UpgradeButton();
		button.Pressed += () => OnButtonPressed(button);
		(ButtonContainer ?? (Node)this).AddChild(button);
		_buttons.Add(button);
		return button;
	}

	private void OnButtonPressed(UpgradeButton button)
	{
		var upgrade = button.Upgrade;
		if (upgrade == null || Selected == null) return;

		if (!ResourceManager.Instance.TrySpend(upgrade.Cost)) {
			EmitSignalUpgradeFailed(Selected, upgrade);
			return;
		}

		EmitSignalUpgradePurchased(Selected, upgrade);
		RefreshAffordable();
	}

	private void RefreshAffordable()
	{
		var rm = ResourceManager.Instance;
		foreach (var b in _buttons) {
			if (b.Upgrade == null) continue;
			b.Disabled = !rm.CanAfford(b.Upgrade.Cost);
		}
	}

	private void OnResourceChanged(ResourceType type, float amount) => RefreshAffordable();
}