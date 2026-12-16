using Godot;
using Generations.scripts.world;

/// <summary>
/// Одна строка стоимости: тип ресурса + количество.
/// Отдельный Resource, чтобы удобно редактировать массивом в инспекторе.
/// </summary>
[GlobalClass]
public partial class ResourceCost : Resource
{
    [Export] public ResourceType Type = ResourceType.Copper;
    [Export] public float Amount;
}