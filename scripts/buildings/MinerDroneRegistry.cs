using System.Collections.Generic;
using Generations.scripts.buildings;
using Generations.scripts.world;
using Godot;

public static class MinerDroneRegistry
{
    public const int MinersPerDrone = 5;

    private static readonly Dictionary<ResourceType, List<ResourceDrone>> _dronesByType = new();

    public static ResourceDrone AttachOrCreate(Miner miner, World world)
    {
        if (!_dronesByType.TryGetValue(miner.Type, out var list))
        {
            list = new List<ResourceDrone>();
            _dronesByType[miner.Type] = list;
        }

        // Чистим мёртвые ссылки
        list.RemoveAll(d => d == null || !GodotObject.IsInstanceValid(d));

        // Ищем дрон с недобором майнеров (до 5 на дрон)
        foreach (var drone in list)
        {
            if (drone.AssignedMinersCount < MinersPerDrone)
            {
                drone.RegisterMiner(miner);
                return drone;
            }
        }

        // Иначе первый майнер в пачке спавнит нового дрона
        var newDrone = StaticBuilding.Drone.Instantiate<ResourceDrone>();
        newDrone.Position = miner.Position;
        newDrone.BindPos = miner.Position;
        newDrone.RegisterMiner(miner);
        world.AddChild(newDrone);
        list.Add(newDrone);
        return newDrone;
    }

    public static void Detach(Miner miner, ResourceDrone drone)
    {
        if (drone == null || !GodotObject.IsInstanceValid(drone))
            return;

        drone.UnregisterMiner(miner);

        if (drone.AssignedMinersCount == 0)
        {
            if (_dronesByType.TryGetValue(miner.Type, out var list))
                list.Remove(drone);
            drone.QueueFree();
        }
    }
}