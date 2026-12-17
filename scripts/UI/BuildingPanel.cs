using Godot;
using System.Collections.Generic;
using Generations.scripts.buildings;
using Generations.scripts.UI;
using Generations.scripts.world;

public partial class BuildingPanel : Control
{
	[Signal] public delegate void UpgradePurchasedEventHandler(Building building, ButtonResource upgrade, int newLevel);

	[Signal] public delegate void UpgradeFailedEventHandler(Building building, ButtonResource upgrade);

	[Signal] public delegate void SelectionChangedEventHandler(Building building);

	[ExportGroup("Описание")]
	[Export] public Label NameLabel;
	[Export] public Label DescriptionLabel;

	[ExportGroup("Здоровье")]
	[Export] public Line2D HpLine;
	[Export] public float HpLineMaxLength = 80f;
	[Export] public Label ShieldLabel;

	[ExportGroup("Улучшения")] [Export] public Line2D ProgressBar;
	[Export] public Container ButtonContainer;
	[Export] public int InitialButtons = 5;
	[Export] public Vector2 ButtonSize = new(48, 48);
	[Export] public Texture2D LockTexture;

	[ExportGroup("")]
	[Export] public bool HideWhenEmpty = true;

	public Building Selected { get; private set; }

	private readonly List<UpgradeButton> _buttons = [];

	private float _shield=0, _hp=0;
	public override void _Ready()
	{
		for (int i = 0; i < InitialButtons; i++)
			CreateButton().Clear();

		if (HpLine != null) {
			HpLine.ClearPoints();
			HpLine.AddPoint(Vector2.Zero);
			HpLine.AddPoint(new Vector2(HpLineMaxLength, 0));
		}
		if (ProgressBar != null) {
			ProgressBar.ClearPoints();
			ProgressBar.AddPoint(Vector2.Zero);
			ProgressBar.AddPoint(Vector2.Zero);
			ProgressBar.Visible = false;
		}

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
		Selected.HealthChanged += OnHealthChanged;
		Selected.ShieldChanged += OnShieldChanged;

		NameLabel.Text = building.BuildingName;
		DescriptionLabel.Text = building.BuildingDescription;
		UpdateHp(building.HpRatio, building.Hp);
		UpdateShield(building.Shield);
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
		UpdateHp(0f, 0);
		_hp = 0;
		_shield = 0;
		if (ShieldLabel != null) ShieldLabel.Text = "";
		ShowUpgrades(null);
		
		if (Selected is IHasProgress initialProgress)
			SetProgressLine(initialProgress.Progress, true);
		else
			SetProgressLine(0f, false);

		if (HideWhenEmpty) Visible = false;
		EmitSignalSelectionChanged(null);
		
		
	}

	private void UnhookSelected()
	{
		if (Selected == null || !IsInstanceValid(Selected)) return;

		Selected.TreeExiting -= OnSelectedExiting;
		Selected.HealthChanged -= OnHealthChanged;
		Selected.ShieldChanged -= OnShieldChanged;

		if (Selected is Shooter s)
			s.MayDraw = false;
	}

	private void OnSelectedExiting() => Deselect();


	private void OnHealthChanged(float hp, float maxHp) =>
		UpdateHp(maxHp > 0 ? hp / maxHp : 0f, hp);

	private void OnShieldChanged(float shield) => UpdateShield(shield);

	private void UpdateHp(float ratio, float current = 0f)
	{
		if (HpLine == null || HpLine.GetPointCount() < 2) return;
		float length = HpLineMaxLength * Mathf.Clamp(ratio, 0f, 1f);
		HpLine.SetPointPosition(1, new Vector2(length, 0));
		_hp = current;
		ShieldLabel.Text = $"Защита: {_shield* 100f:0}% \nХП:{_hp}";
	}

	private void UpdateShield(float shield)
	{
		_shield = shield;
		ShieldLabel.Text = $"Защита: {_shield * 100f:0}% \nХП:{_hp}";
	}

	// ---------- Улучшения ----------

	private void ShowUpgrades(BuildingUpgradeResource upgrades)
	{
		var list = upgrades?.Upgrades ?? [];

		while (_buttons.Count < list.Length)
			CreateButton();

		for (int i = 0; i < _buttons.Count; i++) {
			if (i < list.Length && list[i] != null && Selected != null) {
				var upgrade = list[i];
				string lockedTooltip = Selected.IsUpgradeUnlocked(upgrade)
					? null
					: upgrade.GetLockedTooltip(FindName(list, upgrade.RequiredUpgradeId));

				_buttons[i].Setup(upgrade, Selected.GetUpgradeLevel(upgrade), lockedTooltip, LockTexture);
			} else {
				_buttons[i].Clear();
			}
		}

		RefreshAffordable();
	}

	private static string FindName(ButtonResource[] list, string id)
	{
		foreach (var u in list)
			if (u != null && u.Id == id)
				return u.Id;
		return id;
	}

	private UpgradeButton CreateButton()
	{
		var button = new UpgradeButton();
		button.CustomMinimumSize = ButtonSize;
		button.Pressed += () => OnButtonPressed(button);
		(ButtonContainer ?? (Node)this).AddChild(button);
		_buttons.Add(button);
		return button;
	}

	private void OnButtonPressed(UpgradeButton button)
	{
		var upgrade = button.Upgrade;
		if (upgrade == null || Selected == null || button.IsMaxed || button.IsLocked) return;

		float mult = upgrade.GetCostMultiplier(button.Level);
		if (!ResourceManager.Instance.TrySpend(upgrade.Cost, mult)) {
			EmitSignalUpgradeFailed(Selected, upgrade);
			return;
		}

		int newLevel = Selected.IncreaseUpgradeLevel(upgrade);
		ShowUpgrades(Selected.Upgrades);

		EmitSignalUpgradePurchased(Selected, upgrade, newLevel);
	}

	private void RefreshAffordable()
	{
		var rm = ResourceManager.Instance;
		foreach (var b in _buttons) {
			if (b.Upgrade == null) continue;
			b.Disabled = b.IsMaxed || b.IsLocked ||
			             !rm.CanAfford(b.Upgrade.Cost, b.Upgrade.GetCostMultiplier(b.Level));
		}
	}
	
	public override void _Process(double delta)
	{
		if (!Visible || Selected == null || !IsInstanceValid(Selected)) {
			SetProgressLine(0f, false);
			return;
		}

		if (Selected is IHasProgress progressSource) {
			SetProgressLine(progressSource.Progress, true);
		} else {
			SetProgressLine(0f, false);
		}
	}

	private void SetProgressLine(float ratio, bool show)
	{
		if (ProgressBar == null) return;

		ProgressBar.Visible = show;
		if (!show || ProgressBar.GetPointCount() < 2) return;

		float length = HpLineMaxLength * Mathf.Clamp(ratio, 0f, 1f);
		ProgressBar.SetPointPosition(1, new Vector2(length, 0));
	}

	private void OnResourceChanged(ResourceType type, float amount) => RefreshAffordable();
}