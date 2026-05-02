using Godot;

namespace BatGame.Scenes;
public partial class DayNightManager : Node
{

    private static readonly NodePath BACKGROUND_MODULATE_PATH = new("%BackgroundCanvasModulate");
    private static readonly NodePath ENEMIES_MODULATE_PATH = new("%EnemyCanvasModulate");
    /// <summary>
    /// Relative to the "CanvasModulate" Node
    /// </summary>
    private static readonly NodePath COLOR_PROPERTY_PATH = new("color");
    private static readonly Color ORIGINAL_COLOR = new(1.0f, 1.0f, 1.0f, 1.0f);
    private static readonly Color BACKGROUND_END_COLOR = new(0.0f, 0.0f, 0.1f, 1);
    private static readonly Color ENEMIES_END_COLOR = new(0.0f, 0.0f, 0.05f, 0.33f);
    private static readonly float SUNSET_DURATION = 60.0f;

    private CanvasModulate backgroundModulate;
    private CanvasModulate enemiesModulate;
    private Tween backgroundTween;
    private Tween enemiesTween;

    public override void _Ready()
    {
        base._Ready();
        backgroundModulate = GetNode<CanvasModulate>(BACKGROUND_MODULATE_PATH);
        enemiesModulate = GetNode<CanvasModulate>(ENEMIES_MODULATE_PATH);

        Reset();
    }

    public void Reset()
    {
        backgroundTween?.Kill();
        enemiesTween?.Kill();

        backgroundModulate.Color = ORIGINAL_COLOR;
        enemiesModulate.Color = ORIGINAL_COLOR;
    }

    public void StartSunset()
    {
        backgroundTween = backgroundModulate.CreateTween();
        backgroundTween.SetEase(Tween.EaseType.Out);
        backgroundTween.SetTrans(Tween.TransitionType.Quad);
        backgroundTween.TweenProperty(backgroundModulate, COLOR_PROPERTY_PATH, BACKGROUND_END_COLOR, SUNSET_DURATION);

        enemiesTween = backgroundModulate.CreateTween();
        enemiesTween.SetEase(Tween.EaseType.Out);
        enemiesTween.SetTrans(Tween.TransitionType.Quad);
        enemiesTween.TweenProperty(enemiesModulate, COLOR_PROPERTY_PATH, ENEMIES_END_COLOR, SUNSET_DURATION);
    }

    public void RevealEnemies()
    {

    }
}
