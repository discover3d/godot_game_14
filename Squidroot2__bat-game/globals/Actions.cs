using System;
using Godot;

namespace BatGame.Globals;

/// <summary>
/// Class with constants for actions that are used.
/// </summary>
public static class Actions
{
    public static readonly String FLAP = "flap";
    public static readonly String MOVE_LEFT = "move_left";
    public static readonly String MOVE_RIGHT = "move_right";
    public static readonly String SCREETCH = "screetch";


    static public void Validate()
    {
        if (!InputMap.HasAction(FLAP)) { throw new InvalidOperationException("Missing Action: " + FLAP); }
        if (!InputMap.HasAction(MOVE_LEFT)) { throw new InvalidOperationException("Missing Action: " + MOVE_LEFT); }
        if (!InputMap.HasAction(MOVE_RIGHT)) { throw new InvalidOperationException("Missing Action: " + MOVE_RIGHT); }
        if (!InputMap.HasAction(SCREETCH)) { throw new InvalidOperationException("Missing Action: " + SCREETCH); }
        GD.Print("All Actions Validated");
    }
}