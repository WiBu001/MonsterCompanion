using Godot;

public partial class Mascot : Node2D
{
	[Signal] public delegate void RightClickedEventHandler();

	private const float Radius = 50f;
	private const ulong HoldMs = 300;
	private const float DragDistance = 6f;
	private static readonly Vector2 Center = new(120, 90);

	private Label _status;
	private Label _dialogue;
	private Timer _dialogueTimer;
	private string _lastStatus = "";

	private bool _pressed;
	private bool _dragging;
	private ulong _pressTime;
	private Vector2I _pressMouse;
	private Vector2I _pressWindow;

	public override void _Ready()
	{
		_status = GetNode<Label>("Status");
		_dialogue = GetNode<Label>("Dialogue");
		_dialogue.Text = "";

		_dialogueTimer = new Timer { WaitTime = 3.0, OneShot = true };
		_dialogueTimer.Timeout += () => _dialogue.Text = "";
		AddChild(_dialogueTimer);
	}

	public override void _Draw()
	{
		DrawCircle(Center, Radius, new Color("ffc857"));
		DrawCircle(Center + new Vector2(-16, -8), 6, new Color("24303f"));
		DrawCircle(Center + new Vector2(16, -8), 6, new Color("24303f"));
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Right, Pressed: true } right
			&& right.Position.DistanceTo(Center) <= Radius)
		{
			EmitSignal(SignalName.RightClicked);
			return;
		}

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
			if (!_dragging) Say("Hi!");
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

	public void ShowStatus(string status, int seconds, int gems)
	{
		_status.Text = $"{status} {seconds / 60:00}:{seconds % 60:00} | {gems} gems";

		// Speak only when the status changes, not every second
		if (status == _lastStatus) return;
		_lastStatus = status;

		Say(status switch
		{
			"Work" => "Let's focus!",
			"Distraction" => "*yawn*",
			"Away" => "Zzz...",
			_ => "Hmm?"
		});
	}

	public void Say(string line)
	{
		_dialogue.Text = line;
		_dialogueTimer.Start();
	}
}
