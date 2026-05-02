using Godot;

namespace BatGame.Scenes;

public interface IBoundaryHandler
{
    public void Initialize(Enemy parent);
    public void onBoundaryDetector_BoundaryEntered(Boundary boundary);
    public void onBoundaryDetector_BoundaryExited(Boundary boundary);
}