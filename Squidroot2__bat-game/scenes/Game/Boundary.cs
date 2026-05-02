using Godot;

namespace BatGame.Scenes;
public partial class Boundary : Area2D
{
    [Export]
    public BoundaryType BoundaryType { get; set; } = BoundaryType.Top;
}

public enum BoundaryType
{
    Top,
    Bottom,
    Left,
    Right,
}
