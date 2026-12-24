using Godot;
using Generations.scripts.buildings;
using Generations.scripts.world;
using System.Collections.Generic;

public partial class Furnace : Building, IEnergyProducer, IHasProgress, IHasInput
{
	[Export] public float MaxPower = 50f;
	[Export] public float CoalBurnTime = 5f;
	[Export] public float WoodBurnTime = 2f;
	[Export] public float WoodPowerMultiplier = 0.6f;
	[Export] public Sprite2D heatTexture;

	[Export] public CpuParticles2D smokeParticles2D;

	[Export]  public float MaxCapacity =10;
	float _currentCapacity = 0;

	Dictionary<ResourceType, float> Inventory =new() { { ResourceType.Coal, 0 }, { ResourceType.Wood, 0 } };
	public bool Dispatchable => true;

	/// <summary>Чем сейчас топим (Null — не горит).</summary>
	public ResourceType CurrentFuel { get; private set; } = ResourceType.Null;
	public bool IsBurning => _burnLeft > 0;

	private float _currentBurnDuration;
	private float _burnLeft;

	public float Progress
	{
		get {
			if (_burnLeft <= 0f || _currentBurnDuration <= 0.0001f)
				return 0f;

			float remainingRatio = Mathf.Clamp(_burnLeft / _currentBurnDuration, 0f, 1f);
			return remainingRatio; 
		}
	}

	public override void _Ready()
	{
		base._Ready();
	}

	public float Produce(float requested, float delta)
	{
		if (requested <= 0) return 0;

		float produced = 0;
		float timeLeft = delta;

		while (timeLeft > 0 && produced < requested)
		{
			if (_burnLeft <= 0 && !TryRefuel())
			{
				smokeParticles2D.Emitting = false;
				heatTexture.Modulate -= new Color(0, 0, 0f, 0.1f);
				break;

			}

			if (heatTexture.Modulate.A < 1) heatTexture.Modulate += new Color(0.0f, 0.0f, 0.0f, 0.1f);
			smokeParticles2D.Emitting = true;
			float power = MaxPower * (CurrentFuel == ResourceType.Wood ? WoodPowerMultiplier : 1f);
			if (power <= 0) break;

			float t = Mathf.Min(timeLeft, Mathf.Min(_burnLeft, (requested - produced) / power));
			produced += power * t;
			_burnLeft -= t;
			timeLeft -= t;
		}

		return produced;
	}

	private bool TryRefuel()
	{
		//TODO full remake.
		

		if (CanConsumeResource(ResourceType.Coal, 1))
		{
			Inventory[ResourceType.Coal] -= 1;
			CurrentFuel = ResourceType.Coal;
			_burnLeft += CoalBurnTime;
			_currentBurnDuration = CoalBurnTime;
			return true;
		}

		if (CanConsumeResource(ResourceType.Wood, 1))
		{
			Inventory[ResourceType.Wood] -=1;
			CurrentFuel = ResourceType.Wood;
			_burnLeft += WoodBurnTime;
			_currentBurnDuration = WoodBurnTime;
			return true;
		}

		CurrentFuel = ResourceType.Null;
		_burnLeft = 0;
		_currentBurnDuration = 0;
		return false;
	}

	public bool CanPut { get; set; }

	public void Put(ResourceType type, float amount)
	{
		if (amount + _currentCapacity > MaxCapacity)
			Inventory[type] += MaxCapacity - _currentCapacity;
		else 
			Inventory[type] += amount;
	}

    public bool CanConsumeResource(ResourceType type, float amount) => Inventory[type] >= amount;
}