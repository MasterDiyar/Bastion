using Godot;
using System;

public partial class BuildingPicker : Control
{
    [Export] public BuildingButton zaglushka;
    [Export] public TextureRect Image, Inner;
    [Export] public float CellSize = 64f;
    [Export] public Vector2 GridOffset = new Vector2(32f, 32f);

    private MainCam _cam;
    private bool isPicking = false;

    public override void _Ready()
    {
        zaglushka.Pressed += () =>
        {
            isPicking = true;
            Image.Texture = zaglushka.Icon;
        };

        if (GameManager.Instance.Camera != null)
            _cam = GameManager.Instance.Camera;
        else
            GameManager.Instance.CameraAssigned += AssembleCam;
    }

    public void AssembleCam(MainCam camera)
    {
        _cam = camera;
    }

    public override void _Process(double delta)
    {
        Inner.Visible = isPicking;
        if (!isPicking || _cam == null) return;

        Vector2 worldMouse = _cam.GetGlobalMousePosition();
        Vector2 snappedWorldPos = SnapWorldPosition(worldMouse);

        Transform2D canvasTransform = GetViewport().GetCanvasTransform();
        Vector2 screenPos = canvasTransform * snappedWorldPos;
        Inner.Position = GetGlobalTransform().AffineInverse() * screenPos;
        Inner.Scale = _cam.Zoom;

        if (Input.IsActionJustPressed("lm"))
        {
            var world = GameManager.Instance.Game?.World;
            if (world != null)
            {
                world.AddBuilding(zaglushka.Building, snappedWorldPos);
            }
            isPicking = false;
        }
    }

    private Vector2 SnapWorldPosition(Vector2 worldPos)
    {
        Vector2 shifted = worldPos - GridOffset;
        float gx = MathF.Floor(shifted.X / CellSize);
        float gy = MathF.Floor(shifted.Y / CellSize);
        return new Vector2(gx, gy) * CellSize + GridOffset;
    }
}