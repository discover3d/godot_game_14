using Godot;
using System.Linq;

namespace BatGame.Scenes;
public partial class EchoManager : Node
{
    private static readonly NodePath ENEMY_CONTAINER_PATH = new("%EnemyContainer");
    private static readonly NodePath ECHO_LAYER_PATH = new("%EchoLayer");

    private Node enemyContainer;
    private CanvasLayer echoLayer;

    public override void _Ready()
    {
        base._Ready();
        enemyContainer = GetNode<Node>(ENEMY_CONTAINER_PATH);
        echoLayer = GetNode<CanvasLayer>(ECHO_LAYER_PATH);
    }

    private void addEcho(Texture2D enemyTexture, Vector2 position, Vector2 scale)
    {
        Sprite2D sprite = new()
        {
            Texture = enemyTexture,
            Position = position,
            Scale = scale,
        };
        echoLayer.AddChild(sprite);
    }

    private void onPlayer_Screetched()
    {
        foreach (Enemy enemy in enemyContainer.GetChildren().Cast<Enemy>())
        {
            addEcho(enemy.Texture, enemy.Position, enemy.SpriteScale);
        }
    }
}
