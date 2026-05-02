using Godot;

namespace BatGame.Scenes;

public partial class BoundaryDetector : Area2D
{
    [Signal]
    public delegate void BoundaryEnteredEventHandler(Boundary boundary);

    [Signal]
    public delegate void BoundaryExitedEventHandler(Boundary boundary);

    /// <summary>
    /// Relays the area entered after casting to a Boundary
    /// </summary>
    /// <param name="area">Area Entered. Should be a Boundary type</param>
    public void onBoundaryEntered(Area2D area)
    {
        Boundary boundary = (Boundary)area;
        GD.Print("Boundary Entered!");
        EmitSignal(SignalName.BoundaryEntered, boundary);
    }

    /// <summary>
    /// Relays the are exited after casting to a Boundary
    /// </summary>
    /// <param name="area">Area Exited. Should be a Boundary type</param>
    public void onBoundaryExited(Area2D area)
    {
        Boundary boundary = (Boundary)area;
        EmitSignal(SignalName.BoundaryExited, boundary);
    }
}
