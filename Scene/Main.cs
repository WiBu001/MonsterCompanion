using Godot;

public partial class Main : Node
{
	private const int Margin = 12;

	public override void _Ready()
	{
		var tracker = GetNode<AppTracker>("AppTracker");
		var mascot = GetNode<Mascot>("Mascot");

		tracker.AppChanged += mascot.OnAppChanged;

		MoveToBottomRight();
	}

	private void MoveToBottomRight()
	{
		Window window = GetWindow();
		Rect2I screen = DisplayServer.ScreenGetUsableRect(window.CurrentScreen);
		window.Position = screen.End - window.Size - new Vector2I(Margin, Margin);
	}
}
