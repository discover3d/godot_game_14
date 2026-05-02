using System;
using Godot;

namespace BatGame.Scenes;

public partial class WrappingBoundaryHandler : Node, IBoundaryHandler
{
    private Boundary startingBoundary;
    private bool hasEnteredGameArea = false;
    private int windowWidth;
    private Enemy parent;

    public override void _Ready()
    {
        base._Ready();
        windowWidth = ProjectSettings.GetSetting("display/window/size/viewport_width").As<int>();

    }


    public void Initialize(Enemy parent)
    {
        this.parent = parent;
    }

    public void onBoundaryDetector_BoundaryEntered(Boundary boundary)
    {
        GD.Print("Received Boundary Entered!");
        if (hasEnteredGameArea)
        {
            switch (boundary.BoundaryType)
            {
                case BoundaryType.Left:
                    parent.Position += Vector2.Right * windowWidth;
                    break;

                case BoundaryType.Right:
                    parent.Position += Vector2.Left * windowWidth;
                    GD.Print("Wrapping!");
                    break;

                case BoundaryType.Top:
                    parent.Position = new Vector2(parent.Position.X, 0);
                    break;

                case BoundaryType.Bottom:
                    parent.Position = new Vector2(parent.Position.X, boundary.Position.Y);
                    break;

                default:
                    throw new InvalidOperationException("Invalid Boundary: " + boundary.ToString());
            };
        }
        else
        {

            // We haven't entered the game area yet so assume the first boundary we see is our starting boundary

            startingBoundary ??= boundary;
            GD.Print("Assigning Starting Boundary: " + startingBoundary.ToString());
        }
    }

    public void onBoundaryDetector_BoundaryExited(Boundary boundary)
    {
        if (!hasEnteredGameArea && boundary == startingBoundary)
        {
            // We left our starting boundary. Set hasEnteredGameArea to true to start the normal wrapping behavior
            GD.Print("Entering Game Area");
            hasEnteredGameArea = true;
        }
    }
}