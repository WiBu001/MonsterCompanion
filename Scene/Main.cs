using System;
using Godot;

public partial class Main : Node
{
	private const int Margin = 12;
	private const int SaveEverySeconds = 10;

	private Wallet _wallet;
	private Mascot _mascot;
	private GachaWindow _gachaWindow;
	private int _unsavedSeconds;

	public override void _Ready()
	{
		var tracker = GetNode<AppTracker>("AppTracker");
		var counter = GetNode<FocusCounter>("FocusCounter");
		_mascot = GetNode<Mascot>("Mascot");
		_wallet = new Wallet(SaveService.Load());

		tracker.AppChanged += (name, title) =>
			counter.Category = AppClassifier.Classify(name, title);
		counter.Ticked += OnTicked;

		_gachaWindow = new GachaWindow();
		AddChild(_gachaWindow);

		_mascot.RightClicked += () => _gachaWindow.Open(_wallet.Data.Gems);
		_gachaWindow.PullRequested += OnPullRequested;

		MoveToBottomRight();
	}

	public override void _ExitTree()
	{
		if (_wallet != null) SaveService.Save(_wallet.Data);
	}

	private void OnTicked(string status)
	{
		int bonus = _wallet.Tick(status == "Work", DateTime.Now);

		_mascot.ShowStatus(status, _wallet.Data.TodaySeconds, _wallet.Data.Gems);
		if (bonus > 0) _mascot.Say($"Bonus! +{bonus} gems");

		if (_gachaWindow.Visible) _gachaWindow.Refresh(_wallet.Data.Gems);

		_unsavedSeconds++;
		if (_unsavedSeconds >= SaveEverySeconds || bonus > 0)
		{
			SaveService.Save(_wallet.Data);
			_unsavedSeconds = 0;
		}
	}

	private void OnPullRequested()
	{
		_gachaWindow.ShowResult(Gacha.Pull(_wallet.Data));
		_gachaWindow.Refresh(_wallet.Data.Gems);
		SaveService.Save(_wallet.Data);
	}

	private void MoveToBottomRight()
	{
		Window window = GetWindow();
		Rect2I screen = DisplayServer.ScreenGetUsableRect(window.CurrentScreen);
		window.Position = screen.End - window.Size - new Vector2I(Margin, Margin);
	}
}
