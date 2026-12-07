using Godot;
public partial class Rotator : Node {
	[Export] public Node2D node_to_rotate;
	[Export] public float RotateSpeed = 3.14f;
	public bool IsRotating = true;
	public override void _Ready() => node_to_rotate ??= GetParent<Node2D>();
	public override void _Process(double delta) => node_to_rotate.Rotate(IsRotating ? (float)delta * RotateSpeed: 0);
}