using System;
using System.Collections.Generic;
using Generations.scripts.buildings;
using Godot;

namespace Generations.scripts.unit;

public static class GlobalAI
{
    private static readonly AStar2D AStar = new();
    private static readonly Dictionary<Vector2I, long> CoordToId = new();
    private static readonly Dictionary<Vector2I, float> DynamicPenalties = new();

    private static World _boundWorld;
    private static Rect2I _bounds = new(-32, -32, 65, 65);
    private static bool _isDirty = true;

    private static readonly Vector2I[] NeighborOffsets =
    {
        new(1, 0), new(-1, 0), new(0, 1), new(0, -1),
        new(1, 1), new(-1, 1), new(1, -1), new(-1, -1)
    };

    /// <summary>
    /// Запрашивает путь до ближайшего здания targetType (вызывать при спавне / смене цели / после удара).
    /// </summary>
    public static Queue<Vector2> RequestPathToNearest(
        Vector2 currentPoint,
        Buildings targetType,
        out Building nearestBuilding)
    {
        nearestBuilding = null;
        var queue = new Queue<Vector2>();

        World world = GameManager.Instance?.Game?.World;
        if (world == null)
            return queue;

        EnsureWorldSubscription(world);
        if (_isDirty)
            RebuildGraph(world);

        if (!TryFindNearestBuilding(world, currentPoint, targetType, out Vector2I goalCell, out nearestBuilding))
            return queue;

        Vector2I startCell = WorldToGrid(world, currentPoint);
        Vector2 goalWorld = GridToWorld(world, goalCell);

        if (startCell == goalCell)
        {
            queue.Enqueue(goalWorld);
            return queue;
        }

        long startId = EnsurePointInGraph(world, startCell);
        long goalId = EnsurePointInGraph(world, goalCell);

        Vector2[] path = AStar.GetPointPath(startId, goalId);
        if (path.Length == 0)
        {
            queue.Enqueue(goalWorld);
            return queue;
        }

        for (int i = 0; i < path.Length; i++)
        {
            // Пропускаем точку совсем рядом со стартом, чтобы юнит не дергался на месте
            if (i == 0 && path[i].DistanceSquaredTo(currentPoint) < 16f)
                continue;

            queue.Enqueue(path[i]);
        }

        if (queue.Count == 0)
            queue.Enqueue(goalWorld);

        return queue;
    }

    /// <summary>
    /// Добавляет временный штраф сопротивления в точке удара/застревания (в мировых координатах),
    /// чтобы следующий перерасчёт пути увел юнит в обход.
    /// </summary>
    public static void RegisterObstacleHit(Vector2 hitWorldPos, float penalty = 12f)
    {
        World world = GameManager.Instance?.Game?.World;
        if (world == null)
            return;

        Vector2I cell = WorldToGrid(world, hitWorldPos);
        DynamicPenalties[cell] = Math.Max(DynamicPenalties.GetValueOrDefault(cell, 0f), penalty);

        if (CoordToId.TryGetValue(cell, out long id) && AStar.HasPoint(id))
        {
            float baseWeight = ComputeResistanceWeight(world, cell);
            AStar.SetPointWeightScale(id, baseWeight);
        }
    }

    public static void MarkDirty()
    {
        DynamicPenalties.Clear();
        _isDirty = true;
    }

    private static void EnsureWorldSubscription(World world)
    {
        if (_boundWorld == world)
            return;

        if (_boundWorld != null)
            _boundWorld.ReCalculate -= OnWorldReCalculate;

        _boundWorld = world;
        _boundWorld.ReCalculate += OnWorldReCalculate;
        _isDirty = true;
    }

    private static void OnWorldReCalculate(Godot.Collections.Dictionary<Vector2I, Building> _)
    {
        MarkDirty();
    }

    private static void RebuildGraph(World world)
    {
        AStar.Clear();
        CoordToId.Clear();

        int minX = _bounds.Position.X;
        int minY = _bounds.Position.Y;
        int maxX = _bounds.End.X;
        int maxY = _bounds.End.Y;

        foreach (Vector2I c in world.IdGrid.Keys)
        {
            minX = Math.Min(minX, c.X - 8);
            minY = Math.Min(minY, c.Y - 8);
            maxX = Math.Max(maxX, c.X + 8);
            maxY = Math.Max(maxY, c.Y + 8);
        }

        _bounds = new Rect2I(minX, minY, maxX - minX, maxY - minY);

        for (int x = _bounds.Position.X; x < _bounds.End.X; x++)
        {
            for (int y = _bounds.Position.Y; y < _bounds.End.Y; y++)
            {
                Vector2I cell = new(x, y);
                long id = GetOrCreateId(cell);
                AStar.AddPoint(id, GridToWorld(world, cell), ComputeResistanceWeight(world, cell));
            }
        }

        for (int x = _bounds.Position.X; x < _bounds.End.X; x++)
        {
            for (int y = _bounds.Position.Y; y < _bounds.End.Y; y++)
            {
                Vector2I cell = new(x, y);
                long fromId = CoordToId[cell];

                foreach (Vector2I offset in NeighborOffsets)
                {
                    Vector2I neighbor = cell + offset;
                    if (!CoordToId.TryGetValue(neighbor, out long toId))
                        continue;

                    if (offset.X != 0 && offset.Y != 0)
                    {
                        bool blockedA = world.IdGrid.ContainsKey(new Vector2I(cell.X + offset.X, cell.Y));
                        bool blockedB = world.IdGrid.ContainsKey(new Vector2I(cell.X, cell.Y + offset.Y));
                        if (blockedA && blockedB)
                            continue;
                    }

                    if (!AStar.ArePointsConnected(fromId, toId, bidirectional: true))
                        AStar.ConnectPoints(fromId, toId, bidirectional: true);
                }
            }
        }

        _isDirty = false;
    }

    private static float ComputeResistanceWeight(World world, Vector2I cell)
    {
        float weight = 1.0f;

        if (world.IdGrid.ContainsKey(cell))
            weight += 6.0f;

        int nearby = 0;
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0) continue;
                if (world.IdGrid.ContainsKey(new Vector2I(cell.X + dx, cell.Y + dy)))
                    nearby++;
            }
        }

        weight += nearby * 0.35f;

        if (DynamicPenalties.TryGetValue(cell, out float penalty))
            weight += penalty;

        return weight;
    }

    private static bool TryFindNearestBuilding(
        World world,
        Vector2 currentPoint,
        Buildings targetType,
        out Vector2I bestCell,
        out Building bestBuilding)
    {
        bestCell = default;
        bestBuilding = null;
        float bestDistSq = float.MaxValue;

        foreach (var kvp in world.IdGrid)
        {
            if (kvp.Value != targetType)
                continue;

            if (!world.Grid.TryGetValue(kvp.Key, out Building building) || !GodotObject.IsInstanceValid(building))
                continue;

            float distSq = currentPoint.DistanceSquaredTo(building.GlobalPosition);
            if (distSq < bestDistSq)
            {
                bestDistSq = distSq;
                bestCell = kvp.Key;
                bestBuilding = building;
            }
        }

        return bestBuilding != null;
    }

    private static long EnsurePointInGraph(World world, Vector2I cell)
    {
        if (CoordToId.TryGetValue(cell, out long existingId))
            return existingId;

        long id = GetOrCreateId(cell);
        AStar.AddPoint(id, GridToWorld(world, cell), ComputeResistanceWeight(world, cell));

        foreach (Vector2I offset in NeighborOffsets)
        {
            Vector2I neighbor = cell + offset;
            if (CoordToId.TryGetValue(neighbor, out long neighborId))
                AStar.ConnectPoints(id, neighborId, bidirectional: true);
        }

        return id;
    }

    private static long GetOrCreateId(Vector2I cell)
    {
        if (CoordToId.TryGetValue(cell, out long id))
            return id;

        id = ((long)(uint)cell.X << 32) | (uint)cell.Y;
        CoordToId[cell] = id;
        return id;
    }

    private static Vector2I WorldToGrid(World world, Vector2 worldPos)
    {
        float size = world.CellSize > 0f ? world.CellSize : 64f;
        Vector2 rel = worldPos - world.CenterPosition;
        return new Vector2I(
            (int)MathF.Round(rel.X / size),
            (int)MathF.Round(rel.Y / size)
        );
    }

    private static Vector2 GridToWorld(World world, Vector2I cell)
    {
        float size = world.CellSize > 0f ? world.CellSize : 64f;
        return world.CenterPosition + new Vector2(cell.X, cell.Y) * size;
    }
}