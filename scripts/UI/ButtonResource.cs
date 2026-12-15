
using Godot;

[GlobalClass]
public partial class ButtonResource : Resource
{
    [Export] public Texture2D highButtonTexture;
    [Export] public Texture2D midButtonTexture;
    [Export] public string ToolTipText;
}
