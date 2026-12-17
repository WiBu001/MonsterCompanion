using Godot;

public partial class Mascot : Node2D
{
	private const float Radius = 50f;
	private const ulong HoldMs = 300;
	private const float DragDistance = 6f;
	private static readonly Vector2 Center = new(120, 90);

	private Label _label;
	private bool _pressed;
	private bool _dragging;
	private ulong _pressTime;
	private Vector2I _pressMouse;
	private Vector2I _pressWindow;

	public override void _Ready()
	{
		_label = GetNode<Label>("Label");
	}

	public override void _Draw()
	{
		DrawCircle(Center, Radius, new Color("ffc857"));
		DrawCircle(Center + new Vector2(-16, -8), 6, new Color("24303f"));
		DrawCircle(Center + new Vector2(16, -8), 6, new Color("24303f"));
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is not InputEventMouseButton { ButtonIndex: MouseButton.Left } click) return;

		if (click.Pressed && click.Position.DistanceTo(Center) <= Radius)
		{
			_pressed = true;
			_dragging = false;
			_pressTime = Time.GetTicksMsec();
			_pressMouse = DisplayServer.MouseGetPosition();
			_pressWindow = GetWindow().Position;
		}
		else if (!click.Pressed && _pressed)
		{
			_pressed = false;
			if (!_dragging) _label.Text = "Hi!";
		}
	}

	public override void _Process(double delta)
	{
		if (!_pressed) return;

		Vector2I moved = DisplayServer.MouseGetPosition() - _pressMouse;
		bool heldLongEnough = Time.GetTicksMsec() - _pressTime >= HoldMs;

		if (heldLongEnough || moved.Length() > DragDistance) _dragging = true;
		if (_dragging) GetWindow().Position = _pressWindow + moved;
	}

	public void OnAppChanged(string processName, string title)
	{
		AppCategory category = AppClassifier.Classify(processName, title);
		_label.Text = $"{category}: {processName}";
	}
}
