using Godot;
using System;
using System.Collections.Generic;
using Generations.scripts.buildings;
using Generations.scripts.game;

public partial class EnergyManager : Node, IManager
{
	public static EnergyManager Instance { get; private set; }

	/// <summary>Как часто пересчитывать сеть (сек). Каждый кадр не нужно.</summary>
	[Export] public float TickInterval = 0.25f;

	// Храним ССЫЛКИ на здания, а не числа: потребление может меняться
	// (апгрейды, IsWorking, топливо в печи), и тогда сумма сама будет верной.
	private readonly List<Building> _buildings = new();
	private readonly List<IEnergyProducer> _producers = new();
	private readonly List<IEnergyStorage> _storages = new();

	// Значения для UI (в секунду, по последнему тику)
	public float Demand { get; private set; }
	public float Production { get; private set; }
	public float Stored { get; private set; }
	public float Capacity { get; private set; }

	/// <summary>0..1 — какая доля спроса покрыта. 1 = все здания работают на полную.</summary>
	public float Satisfaction { get; private set; } = 1f;
	public bool InDeficit => Satisfaction < 0.999f;

	/// <summary>Снимок состояния сети для UI.</summary>
	public EnergyStats Stats => new(Production, Demand, Stored, Capacity, Satisfaction);

	/// <summary>
	/// Вызывается после каждого тика. C#-событие, а не [Signal]:
	/// Godot-сигналы не умеют передавать struct, только Variant-типы.
	/// </summary>
	public event Action<EnergyStats> StatsUpdated;

	private float _accum;
	private bool _wasDeficit;

	public override void _EnterTree()
	{
		if (Instance != null && Instance != this) {
			QueueFree();
			return;
		}
		Instance = this;
	}

	public override void _ExitTree()
	{
		if (Instance == this) Instance = null;
	}

	// ---------- Регистрация ----------

	public void Register(Building building)
	{
		if (_buildings.Contains(building)) return;
		_buildings.Add(building);

		if (building is IEnergyProducer producer) {
			// Пассивные в начало, управляемые (печи) в конец:
			// сначала берём «бесплатную» энергию, а топливо жжём только на остаток.
			if (producer.Dispatchable) _producers.Add(producer);
			else _producers.Insert(0, producer);
		}

		if (building is IEnergyStorage storage)
			_storages.Add(storage);
	}

	public void Unregister(Building building)
	{
		_buildings.Remove(building);
		if (building is IEnergyProducer producer) _producers.Remove(producer);
		if (building is IEnergyStorage storage) _storages.Remove(storage);
	}

	public override void _Process(double delta)
	{
		_accum += (float)delta;
		if (_accum < TickInterval) return;

		float dt = _accum;
		_accum = 0;
		Tick(dt);
	}

	private void Tick(float dt)
	{
		float demand = 0;
		foreach (var b in _buildings)
			demand += b.EnergyDemand;
		demand *= dt;

		float capacity = 0, stored = 0;
		foreach (var s in _storages) {
			capacity += s.CapacityEnergy;
			stored += s.StoredEnergy;
		}
		float freeSpace = Mathf.Max(capacity - stored, 0);

		float request = demand + freeSpace;
		float produced = 0;
		foreach (var p in _producers)
			produced += p.Produce(Mathf.Max(request - produced, 0), dt);

		float balance = produced - demand;
		float satisfaction;
		if (balance >= 0) {
			Charge(balance);
			satisfaction = 1f;
		} else {
			float fromBatteries = Discharge(-balance);
			float supplied = produced + fromBatteries;
			satisfaction = demand > 0 ? Mathf.Clamp(supplied / demand, 0, 1) : 1f;
		}

		foreach (var b in _buildings)
			b.PowerSatisfaction = satisfaction;

		// 6. Статистика для UI
		Satisfaction = satisfaction;
		Demand = demand / dt;
		Production = produced / dt;
		Capacity = capacity;
		Stored = 0;
		foreach (var s in _storages) Stored += s.StoredEnergy;

		// 7. Сигнал только при СМЕНЕ состояния, а не каждый кадр
		if (InDeficit != _wasDeficit) {
			_wasDeficit = InDeficit;
			if (InDeficit) EmitSignalDeficitStarted();
			else EmitSignalDeficitEnded();
		}
		StatsUpdated?.Invoke(Stats);
	}

	private void Charge(float amount)
	{
		foreach (var s in _storages) {
			if (amount <= 0) return;
			float space = s.CapacityEnergy - s.StoredEnergy;
			float put = Mathf.Min(space, amount);
			s.StoredEnergy += put;
			amount -= put;
		}
		// остаток (батареи полные) просто теряется
	}

	private float Discharge(float amount)
	{
		float taken = 0;
		foreach (var s in _storages) {
			if (taken >= amount) break;
			float take = Mathf.Min(s.StoredEnergy, amount - taken);
			s.StoredEnergy -= take;
			taken += take;
		}
		return taken;
	}

	public void Reset()
	{
		_buildings.Clear();
		_producers.Clear();
		_storages.Clear();
		Satisfaction = 1f;
		_wasDeficit = false;
	}

	public override string ToString() => Stats.ToString();

	[Signal] public delegate void DeficitStartedEventHandler();
	[Signal] public delegate void DeficitEndedEventHandler();
}

public readonly record struct EnergyStats(
	float Production,
	float Consumption,
	float Stored,
	float Capacity,
	float Satisfaction)
{
	public float Balance => Production - Consumption;

	public bool InDeficit => Satisfaction < 0.999f;

	public float StoredPercent => Capacity > 0 ? Stored / Capacity : 0f;

	public override string ToString() =>
		$"In: {Production:F1}/s\nOut: {Consumption:F1}/s\nStored: {Stored:F0}/{Capacity:F0}";
}
