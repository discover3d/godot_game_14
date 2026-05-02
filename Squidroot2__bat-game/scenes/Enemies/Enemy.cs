using Godot;
using System;

namespace BatGame.Scenes;
public partial class Enemy : CharacterBody2D
{
    private static readonly NodePath AI_NODE_PATH = new("MovementAI");
    private static readonly NodePath BOUNDARY_HANDLER_PATH = new("BoundaryHandler");
    private static readonly NodePath BOUNDARY_DETECTOR_PATH = new("BoundaryDetector");
    private static readonly NodePath SPRITE_PATH = new("Sprite2D");

    private int windowWidth;
    private IMovementAi movementAi;
    // This might be able to be optimized, if necessarry. 
    public Texture2D Texture { get { return GetNode<Sprite2D>(SPRITE_PATH).Texture; } }
    public Vector2 SpriteScale { get { return GetNode<Sprite2D>(SPRITE_PATH).Scale; } }

    public override void _Ready()
    {
        base._Ready();
        movementAi = GetNode<IMovementAi>(AI_NODE_PATH);
        windowWidth = ProjectSettings.GetSetting("display/window/size/viewport_width").As<int>();
        GetNode<IBoundaryHandler>(BOUNDARY_HANDLER_PATH).Initialize(this);

        // Monitoring should be set to true only after the Boundary Handler has been initialized. 
        GetNode<BoundaryDetector>(BOUNDARY_DETECTOR_PATH).Monitoring = true;
    }
    public override void _PhysicsProcess(double delta)
    {
        Vector2 movement = movementAi?.GetMovement(Position, Velocity) ?? Vector2.Zero;

        MoveAndCollide(movement * (float)delta);
    }
}
