using System;
using BatGame.Globals;
using Godot;

namespace BatGame.Scenes;
public partial class Player : CharacterBody2D
{
	[Signal]
	public delegate void CrashedEventHandler();

	[Signal]
	public delegate void ScreetchEventHandler();

	private static readonly float HORIZONTAL_ACCELERATION = 75.0f;
	private static readonly float MAX_HORIZONTAL_SPEED = 1000.0f;
	private static readonly float FLAP_VERTICAL_STRENGTH = 1100.0f;
	private static readonly float FLAP_HORIZONTAL_STRENGTH = 200.0f;

	private static readonly Vector2 TOP_BOUNDARY_BOUNCINESS = new(1.0f, 0.1f);

	/// <summary>
	/// Number of seconds that a screetch is active for
	/// </summary>
	private static readonly double SCREETCH_TIME = 0.5;

	private static readonly NodePath SPRITE_PATH = new("BatSprite");
	private static readonly NodePath FLAP_SOUND_PLAYER_PATH = new("FlapSoundPlayer");
	private static readonly NodePath SCREETCH_SOUND_PLAYER_PATH = new("ScreetchSoundPlayer");
	private static readonly NodePath SCREETCH_TIMER_PATH = new("ScreetchTimer");
	private AnimatedSprite2D sprite;
	private AudioStreamPlayer flapSoundPlayer;
	private AudioStreamPlayer screetchSoundPlayer;
	private Timer screetchTimer;

	// Retrieved from ProjectSettings

	private int gravityStrength;
	private int windowWidth;

	public override void _Ready()
	{
		base._Ready();
		sprite = GetNode<AnimatedSprite2D>(SPRITE_PATH);
		flapSoundPlayer = GetNode<AudioStreamPlayer>(FLAP_SOUND_PLAYER_PATH);
		screetchSoundPlayer = GetNode<AudioStreamPlayer>(SCREETCH_SOUND_PLAYER_PATH);
		screetchTimer = GetNode<Timer>(SCREETCH_TIMER_PATH);

		gravityStrength = ProjectSettings.GetSetting("physics/2d/default_gravity").As<int>();
		windowWidth = ProjectSettings.GetSetting("display/window/size/viewport_width").As<int>();
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		float xDirection = Input.GetAxis(Actions.MOVE_LEFT, Actions.MOVE_RIGHT);
		setSpriteDirection(xDirection);
		velocity.X += xDirection * HORIZONTAL_ACCELERATION;

		if (Input.IsActionJustPressed(Actions.FLAP))
		{
			velocity.Y -= FLAP_VERTICAL_STRENGTH;
			velocity.X += xDirection * FLAP_HORIZONTAL_STRENGTH;
			flapSoundPlayer.Play();
			sprite.Play("flap");
		}

		if (Input.IsActionJustPressed(Actions.SCREETCH))
		{
			// Start also resets a timer that is currently running
			screetchTimer.Start(SCREETCH_TIME);
			screetchSoundPlayer.Play();
			EmitSignal(SignalName.Screetch);
		}

		velocity.Y += gravityStrength;

		// Clamp Speed
		velocity.X = Math.Clamp(velocity.X, -MAX_HORIZONTAL_SPEED, MAX_HORIZONTAL_SPEED);

		Velocity = velocity;
		MoveAndCollide(velocity * (float)delta);
	}

	private void setSpriteDirection(float xDirection)
	{
		if (xDirection < 0)
		{
			sprite.FlipH = true;
		}
		else if (xDirection > 0)
		{
			sprite.FlipH = false;
		}
		else
		{
			// Direction is Zero. Leave sprite as is
		}
	}

	private void onBoundaryDetector_BoundaryEntered(Boundary boundary)
	{
		switch (boundary.BoundaryType)
		{
			case BoundaryType.Left:
				Position += Vector2.Right * windowWidth;
				break;

			case BoundaryType.Right:
				Position += Vector2.Left * windowWidth;
				break;

			case BoundaryType.Top:
				Position = new Vector2(Position.X, 0);
				Velocity = Velocity.Bounce(Vector2.Down) * TOP_BOUNDARY_BOUNCINESS;
				break;

			case BoundaryType.Bottom:
				Position = new Vector2(Position.X, boundary.Position.Y);
				Velocity = Vector2.Zero;
				EmitSignal(SignalName.Crashed);
				break;

			default:
				throw new InvalidOperationException("Invalid Boundary: " + boundary.ToString());
		};
	}
}
