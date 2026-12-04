using Godot;
using System;

public partial class MainCam : Camera2D
{
    [Export] private float CamSpeed = 300f;

    [ExportGroup("Zoom")]
    [Export] private float ZoomStep = 0.1f;
    [Export] private float MinZoom = 0.8f;
    [Export] private float MaxZoom = 3f;
    [Export] private float ZoomLerpSpeed = 6f;

    [ExportGroup("Jitter")]
    [Export] private float JitterFrequency = 35f;

    private Vector2 _targetZoom = Vector2.One;

    private float _jitterTimer = 0f;
    private float _jitterDuration = 0f;
    private float _jitterStrength = 0f;
    private Vector2 _jitterDirection = Vector2.Zero;

    public override void _Ready()
    {
        GameManager.Instance.AssembleCam(this);
        _targetZoom = Zoom;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("sru"))
        {
            SetTargetZoom(_targetZoom.X + ZoomStep);
        }
        else if (@event.IsActionPressed("srd"))
        {
            SetTargetZoom(_targetZoom.X - ZoomStep);
        }
    }

    private void SetTargetZoom(float newScale)
    {
        float clamped = Mathf.Clamp(newScale, MinZoom, MaxZoom);
        _targetZoom = new Vector2(clamped, clamped);
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;

        // Перемещение камеры
        var moveI = Input.GetVector("a", "d", "w", "s");
        Position += moveI * dt * CamSpeed;

        // Плавный зум
        Zoom = Zoom.Lerp(_targetZoom, Mathf.Clamp(dt * ZoomLerpSpeed, 0f, 1f));

        UpdateJitter(dt);
    }

    private void UpdateJitter(float dt)
    {
        if (_jitterTimer > 0f) {
            _jitterTimer = Mathf.Max(0f, _jitterTimer - dt);

            float progress = _jitterDuration > 0f ? (_jitterTimer / _jitterDuration) : 0f;
            float wave = Mathf.Sin((_jitterDuration - _jitterTimer) * JitterFrequency);

            Vector2 dir = _jitterDirection.LengthSquared() > 0.0001f ? 
                _jitterDirection.Normalized() : new Vector2(1f, 0.5f).Normalized();

            Vector2 perp = new Vector2(-dir.Y, dir.X);
            float sideWave = MathF.Sin((_jitterDuration - _jitterTimer) * JitterFrequency * 1.37f + 1.1f);

            Offset = (dir * wave + perp * sideWave * 0.45f) * _jitterStrength * progress;
        }
        else
        {
            Offset = Vector2.Zero;
        }
    }

    /// <summary>
    /// Запускает тряску камеры через синус.
    /// </summary>
    /// <param name="strength">Сила смещения в пикселях</param>
    /// <param name="delay">Длительность тряски в секундах</param>
    /// <param name="direction">Направление импульса/тряски</param>
    public void Jitter(float strength, float delay, Vector2 direction)
    {
        if (delay <= 0f || strength <= 0f)
        {
            _jitterTimer = 0f;
            Offset = Vector2.Zero;
            return;
        }

        _jitterStrength = strength;
        _jitterDuration = delay;
        _jitterTimer = delay;
        _jitterDirection = direction;
    }
}