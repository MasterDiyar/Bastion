using Godot;
using System;
using Generations.scripts.buildings;

public partial class BuildingPicker : Control
{
    [Export] public BuildingButton[] Buttons = [];
    [Export] public TextureRect Image, Inner;
    [Export] public float CellSize = 64f;
    [Export] public Vector2 GridOffset = new Vector2(32f, 32f);

    private MainCam _cam;
    private bool isPicking = false;
    BuildingButton currentBuilding;

    public override void _Ready()
    {
        foreach (BuildingButton b in Buttons) {
            b.Pressed += () => {
                isPicking = true;
                Image.Texture = b.Icon;
                currentBuilding = b;
            };
            
        }

        if (GameManager.Instance.Camera != null)
            _cam = GameManager.Instance.Camera;
        else GameManager.Instance.CameraAssigned += AssembleCam;


        CallDeferred(MethodName.LateReady);
    }

    public void LateReady()
    {
        GameManager.Instance.Game.OnEnterWorld += () => Visible = true;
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
            world?.AddBuilding(currentBuilding.Building, snappedWorldPos);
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