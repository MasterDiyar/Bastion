using Godot;
using System;

public partial class Game : Node2D
{
    [Export] public CanvasLayer UI;
    [Export] public Node2D Pausable;
    [Export] public BuildingPanel BuildingPanel;
    [Export] public DroneUi DroneUi;
    private GameManager game;
    public World World;
    public override void _Ready()
    { 
        game = GameManager.Instance;
        if (game.Game != null) {
            QueueFree();
            return;
        }
        
        game.Game = this;
        game.Pausable = Pausable;
        game.UI = UI;
    }

    [Signal] public delegate void OnEnterWorldEventHandler();
    

}
