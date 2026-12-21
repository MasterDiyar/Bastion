using System;
using System.Collections.Generic;
using Generations.scripts.buildings;
using Godot;

namespace Generations.scripts.unit;

public partial class Krip : Unit
{
    [Signal] public delegate void BuildingCollidedEventHandler(Building building, Vector2 hitPosition);

    private Building _targetCore;
    private Vector2 _movePos;
    private Queue<Vector2> _path = new();
    private bool _hasWaypoint;
    private Vector2 _currentWaypoint;

    private float _retargetTimer;
    private float _repathCooldown;

    public override void _Ready()
    {
        base._Ready();

        if (GetParent() is World world)
            _movePos = world.CenterPosition;

        RecalculateAll();
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        if (_repathCooldown > 0f)
            _repathCooldown -= dt;

        if (!IsValidBuilding(_targetCore))
        {
            _retargetTimer -= dt;
            if (_retargetTimer <= 0f)
            {
                _retargetTimer = 0.25f;
                RecalculateAll();
            }

            if (!IsValidBuilding(_targetCore))
            {
                Velocity = Vector2.Zero;
                return;
            }
        }

        Vector2 desiredTarget = GetNextMoveTarget();
        Vector2 toTarget = desiredTarget - GlobalPosition;
        float distToCore = _targetCore.GlobalPosition.DistanceTo(GlobalPosition);

        if (distToCore <= AttackRadius)
        {
            Rotation = (_targetCore.GlobalPosition - GlobalPosition).Angle();
            Velocity = Vector2.Zero;
            return;
        }

        float angle = toTarget.LengthSquared() > 0.001f
            ? toTarget.Angle()
            : (_targetCore.GlobalPosition - GlobalPosition).Angle();

        Velocity = Vector2.FromAngle(angle) * Speed;
        Rotation = angle;

        MoveAndSlide();
        CheckBuildingCollisions();
    }

    private void CheckBuildingCollisions()
    {
        int count = GetSlideCollisionCount();
        for (int i = 0; i < count; i++)
        {
            KinematicCollision2D collision = GetSlideCollision(i);
            if (collision == null)
                continue;

            Building hitBuilding = FindBuilding(collision.GetCollider());
            if (hitBuilding == null)
                continue;

            // Если дошли до своего целевого ядра — не считаем это препятствием для обхода
            if (hitBuilding == _targetCore)
                continue;

            EmitSignal(SignalName.BuildingCollided, hitBuilding, collision.GetPosition());

            if (_repathCooldown <= 0f)
            {
                _repathCooldown = 0.35f;
                GlobalAI.RegisterObstacleHit(collision.GetPosition());
                RecalculateAll();
            }

            break;
        }
    }

    public void RecalculateAll()
    {
        AcquireNearestCore();

        _path.Clear();
        _hasWaypoint = false;

        if (!IsValidBuilding(_targetCore))
            return;

        _movePos = _targetCore.GlobalPosition;
        _path = GlobalAI.RequestPathToNearest(GlobalPosition, _targetCore.BuildingFlag, out _);
    }

    private Vector2 GetNextMoveTarget( )
    {
        if (!_hasWaypoint && _path.Count > 0)
        {
            _currentWaypoint = _path.Dequeue();
            _hasWaypoint = true;
        }

        if (_hasWaypoint)
        {
            if (GlobalPosition.DistanceSquaredTo(_currentWaypoint) <= 16f)
            {
                _hasWaypoint = false;
                if (_path.Count > 0)
                {
                    _currentWaypoint = _path.Dequeue();
                    _hasWaypoint = true;
                }
            }

            if (_hasWaypoint)
                return _currentWaypoint;
        }

        return _targetCore.GlobalPosition;
    }

    private static Building FindBuilding(GodotObject collider)
    {
        Node current = collider as Node;
        while (current != null)
        {
            if (current is Building building)
                return building;
            current = current.GetParent();
        }
        return null;
    }

    private void AcquireNearestCore()
    {
        _targetCore = null;

        World world = GameManager.Instance?.Game?.World;
        if (world == null)
            return;

        float bestDistSq = float.MaxValue;
        Building bestCore = null;

        foreach (var kvp in world.IdGrid)
        {
            if (!IsCoreType(kvp.Value))
                continue;

            if (!world.Grid.TryGetValue(kvp.Key, out Building building) || !IsValidBuilding(building))
                continue;

            float distSq = GlobalPosition.DistanceSquaredTo(building.GlobalPosition);
            if (distSq < bestDistSq)
            {
                bestDistSq = distSq;
                bestCore = building;
            }
        }

        _targetCore = bestCore;
    }

    private static bool IsCoreType(Buildings type) =>
        type is Buildings.CoreM1 or Buildings.CoreM2 or Buildings.CoreM3;

    private static bool IsValidBuilding(Building building) =>
        building != null && GodotObject.IsInstanceValid(building) && !building.IsQueuedForDeletion();

    public override void TakeDamage(float damage)
    {
        Hp -= damage;
        if (Hp <= 0)
            QueueFree();
    }
}