using Godot;

namespace BatGame.Ui;
public partial class FpsCounter : Label
{
    private static double UPDATE_INTERVAL = 0.2;
    private uint frameCounter = 0;
    private double timeSinceUpdate = 0.0;

    public override void _Process(double delta)
    {
        base._Process(delta);
        frameCounter++;
        timeSinceUpdate += delta;

        if (timeSinceUpdate >= UPDATE_INTERVAL)
        {
            double fps = frameCounter / timeSinceUpdate;
            Text = fps.ToString("F0");

            timeSinceUpdate = 0;
            frameCounter = 0;
        }
    }
}
