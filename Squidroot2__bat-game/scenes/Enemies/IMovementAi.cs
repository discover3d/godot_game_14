using Godot;

namespace BatGame.Scenes;

public interface IMovementAi
{
    public Vector2 GetMovement(Vector2 currentPosition, Vector2 currentVelocity);
}