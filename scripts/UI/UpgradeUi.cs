using Godot;
using System;
using System.Collections.Generic;
using Generations.scripts.UI;

public partial class UpgradeUi : Control
{
	List<UpgradeButton> _buttons = [];
	public void SetUpgrade(BuildingUpgradeResource upgrade)
	{
		if (upgrade.ButtonAmount > _buttons.Count)
		{
			for (int i = 0; i < upgrade.ButtonAmount - _buttons.Count; i++)
			{
				var button = new UpgradeButton();
				var textR = new TextureRect();
				button.AddChild(textR);
				_buttons.Add(button);
			}
		}
		
		for (int i = 0; i < upgrade.ButtonAmount; i++)
		{
			_buttons[i].Visible = true;
			_buttons[i].Icon = upgrade.resource[i].midButtonTexture;
			_buttons[i].TextureRect.Texture = upgrade.resource[i].highButtonTexture;
			_buttons[i].TooltipText = upgrade.resource[i].ToolTipText;
		}

		if (upgrade.ButtonAmount < _buttons.Count)
		{
			for (int i = _buttons.Count - 1; i >= upgrade.ButtonAmount; i--)
			{
				_buttons[i].Visible = false;
			}
		}
	}

	public override void _Ready()
	{
		for (int i = 0; i < 5; i++)
		{
			var button = new UpgradeButton();
			var textR = new TextureRect();
			button.AddChild(textR);
			_buttons.Add(button);
		}
	}
}
