using Godot;
using System.Collections.Generic;
using Generations.scripts.buildings;
using Generations.scripts.UI;
using Generations.scripts.world;

public partial class UpgradeUi : Control
{
	/// <summary>Улучшение куплено: ресурсы уже списаны.</summary>
	[Signal] public delegate void UpgradePurchasedEventHandler(ButtonResource upgrade);

	/// <summary>Нажали, но ресурсов не хватило.</summary>
	[Signal] public delegate void UpgradeFailedEventHandler(ButtonResource upgrade);

	/// <summary>Куда класть кнопки (HBoxContainer / GridContainer). Если не задан — в сам UpgradeUi.</summary>
	[Export] public Container ButtonContainer;
	[Export] public int InitialButtons = 5;

	private readonly List<UpgradeButton> _buttons = [];
	private BuildingUpgradeResource _current;

	public BuildingUpgradeResource Current => _current;

	public override void _Ready()
	{
		for (int i = 0; i < InitialButtons; i++)
			CreateButton().Clear();

		// Когда ресурсы меняются — обновляем, какие кнопки доступны
		ResourceManager.Instance.ResourceChanged += OnResourceChanged;
	}

	public override void _ExitTree()
	{
		if (ResourceManager.Instance != null)
			ResourceManager.Instance.ResourceChanged -= OnResourceChanged;
	}

	public void SetUpgrade(BuildingUpgradeResource upgrade)
	{
		_current = upgrade;
		var list = upgrade?.resource ?? [];

		// Не хватает кнопок — досоздаём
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
		// Подписываемся ОДИН раз при создании. Кнопка сама знает своё улучшение,
		// поэтому при переиспользовании ничего переподписывать не надо.
		button.Pressed += () => OnButtonPressed(button);

		// Раньше кнопки не добавлялись в дерево — поэтому их не было видно
		(ButtonContainer ?? (Node)this).AddChild(button);
		_buttons.Add(button);
		return button;
	}

	private void OnButtonPressed(UpgradeButton button)
	{
		var upgrade = button.Upgrade;
		if (upgrade == null) return;

		if (!ResourceManager.Instance.TrySpend(upgrade.Cost)) {
			EmitSignalUpgradeFailed(upgrade);
			return;
		}

		EmitSignalUpgradePurchased(upgrade);
		RefreshAffordable();
	}

	/// <summary>Кнопки, на которые не хватает ресурсов, делаем неактивными.</summary>
	private void RefreshAffordable()
	{
		var rm = ResourceManager.Instance;
		foreach (var b in _buttons) {
			if (b.Upgrade == null) continue;
			b.Disabled = !rm.CanAfford(b.Upgrade.Cost);
		}
	}

	private void OnResourceChanged(ResourceType type, float amount) => RefreshAffordable();


	public void SetBuilding(Building building)
	{
		if (Heated.Instance.BuildingUpgrade.TryGetValue(building.BuildingFlag, out BuildingUpgradeResource value)) {
			SetUpgrade(value);
		}
	}
}