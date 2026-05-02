using Godot;

namespace BatGame.Scenes;

public partial class StraightMovementAi : Node, IMovementAi
{
    [Export]
    public float speed;

    public Vector2 GetMovement(Vector2 _currentPosition, Vector2 _currentVelocity)
    {
        return new Vector2(speed, 0);
    }


}