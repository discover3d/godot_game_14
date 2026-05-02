using BatGame.Globals;
using Godot;

namespace BatGame.Scenes;

public partial class Main : Node
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
#if DEBUG
		runTests();
#endif
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("ui_cancel"))
		{
			GetTree().Quit();
		}
	}

	static private void runTests()
	{
		Actions.Validate();
	}
}