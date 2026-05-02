using Godot;

namespace BatGame.Ui;
public partial class GuiContainer : MarginContainer
{
    [Signal]
    public delegate void RestartButtonPressedEventHandler();

    private static readonly NodePath ANIMATION_PLAYER_PATH = new("GuiAnimationPlayer");
    private static readonly NodePath GAME_OVER_CONTAINER_PATH = new("%GameOverContainer");
    private static readonly NodePath START_CONTAINER_PATH = new("%StartContainer");
    private static readonly NodePath RESTART_BUTTON_PATH = new("%RestartButton");
    private Control gameOverContainer;
    private Control startContainer;
    private AnimationPlayer animationPlayer;
    private Button restartButton;

    public override void _Ready()
    {
        base._Ready();
        gameOverContainer = GetNode<Control>(GAME_OVER_CONTAINER_PATH);
        startContainer = GetNode<Control>(START_CONTAINER_PATH);
        restartButton = GetNode<Button>(RESTART_BUTTON_PATH);
        animationPlayer = GetNode<AnimationPlayer>(ANIMATION_PLAYER_PATH);

        ResetToReady();
    }

    public void StartGameOver()
    {
        gameOverContainer.Visible = true;
        restartButton.Disabled = false;
        animationPlayer.Play("RevealGameOver");
    }

    public void ResetToReady()
    {
        startContainer.Visible = true;
        gameOverContainer.Visible = false;
        restartButton.Disabled = true;
        animationPlayer.Stop();
    }

    /// <summary>
    /// Hides all elements except HUD
    /// </summary>
    public void StartGame()
    {
        startContainer.Visible = false;
        gameOverContainer.Visible = false;
    }

    /// <summary>
    /// Relays signal up the tree
    /// </summary>
    private void onRestartButton_Pressed()
    {
        EmitSignal(SignalName.RestartButtonPressed);
    }
}
