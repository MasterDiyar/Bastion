using Godot;

[GlobalClass]
public partial class BuildingUpgradeResource : Resource
{
    // ButtonAmount убран: количество кнопок = resource.Length.
    // Раньше их можно было рассинхронизировать и получить IndexOutOfRange.
    [Export] public ButtonResource[] resource = [];
}