namespace Generations.scripts.buildings;


/// <summary>
/// Здание, которое хранит энергию (батарея, ядро).
/// Энергия лежит в самом здании: если его снести, заряд пропадает.
/// </summary>
public interface IEnergyStorage
{
    float CapacityEnergy { get; }
    float StoredEnergy { get; set; }
}

/// <summary>
/// Здание, которое производит энергию.
/// </summary>
public interface IEnergyProducer
{
    /// <summary>
    /// true — производитель «управляемый» (печь): жжёт топливо, только когда сети что-то нужно.
    /// false — «пассивный» (солнечная панель и т.п.): выдаёт энергию всегда, его опрашиваем первым.
    /// </summary>
    bool Dispatchable => false;

    /// <summary>
    /// Произвести энергию за тик.
    /// requested — сколько энергии ещё нужно сети в этом тике (уже с учётом delta).
    /// Возвращает, сколько реально произведено (тоже за тик, не в секунду).
    /// </summary>
    float Produce(float requested, float delta);
}