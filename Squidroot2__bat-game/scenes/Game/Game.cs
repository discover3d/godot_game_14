using BatGame.Globals;
using BatGame.Ui;
using Godot;

namespace BatGame.Scenes;
public partial class Game : Node
{
	private static readonly NodePath PLAYER_PATH = new("%Player");
	private static readonly NodePath GUI_CONTAINER_PATH = new("%GuiContainer");
	private static readonly NodePath DAYNIGHT_MANAGER_PATH = new("%DayNightManager");
	private static readonly NodePath STARTING_POSITION_PATH = new("%StartPosition");
	private GameState state = GameState.Ready;
	private Player player;
	private GuiContainer gui;
	private DayNightManager dayNightManager;
	private Vector2 startPosition;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		gui = GetNode<GuiContainer>(GUI_CONTAINER_PATH);
		dayNightManager = GetNode<DayNightManager>(DAYNIGHT_MANAGER_PATH);
		player = GetNode<Player>(PLAYER_PATH);
		startPosition = GetNode<Marker2D>(STARTING_POSITION_PATH).Position;

		player.SetPhysicsProcess(false);
		readyGame();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (state == GameState.Ready && Input.IsActionJustPressed(Actions.FLAP))
		{
			startGame();
		}
	}

	private void startGame()
	{
		state = GameState.Running;
		player.SetPhysicsProcess(true);
		dayNightManager.StartSunset();
		gui.StartGame();
	}

	private void handleGameOver()
	{
		state = GameState.GameOver;
		player.SetPhysicsProcess(false);
		gui.StartGameOver();
	}

	private void readyGame()
	{
		state = GameState.Ready;
		player.Position = startPosition;
		dayNightManager.Reset();
		gui.ResetToReady();

	}

	private void onPlayer_Crashed()
	{
		handleGameOver();
	}

	private void onPlayer_Screetched()
	{

	}

	private void onPlayer_ScreetchEnded()
	{

	}

	private void onGuiContainer_RestartButtonPressed()
	{
		readyGame();
	}
}

enum GameState
{
	Ready,
	Running,
	Paused,
	GameOver
}