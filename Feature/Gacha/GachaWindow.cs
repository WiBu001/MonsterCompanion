using Godot;

public partial class GachaWindow : Window
{
    [Signal] public delegate void PullRequestedEventHandler();

    private Label _gems;
    private Label _result;
    private Button _button;

    public GachaWindow()
    {
        Title = "Gacha";
        Size = new Vector2I(280, 200);
        Visible = false;
        AlwaysOnTop = true;
        Unresizable = true;
        MaximizeDisabled = true;
        MinimizeDisabled = true; // optional, hides minimize too
    }

    public override void _Ready()
    {
        var background = new PanelContainer();
        background.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        AddChild(background);

        var box = new VBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        background.AddChild(box);

        _gems = new Label { HorizontalAlignment = HorizontalAlignment.Center };
        _result = new Label { HorizontalAlignment = HorizontalAlignment.Center };
        _button = new Button { Text = $"Pull ({Gacha.Cost} gems)" };
        _button.Pressed += () => EmitSignal(SignalName.PullRequested);

        box.AddChild(_gems);
        box.AddChild(_result);
        box.AddChild(_button);

        CloseRequested += Hide;
    }

    public void Open(int gems)
    {
        Rect2I screen = DisplayServer.ScreenGetUsableRect();
        Position = screen.Position + (screen.Size - Size) / 2;
        _result.Text = "";
        Refresh(gems);
        Show();
    }

    public void Refresh(int gems)
    {
        _gems.Text = $"{gems} gems";
        _button.Disabled = gems < Gacha.Cost;
    }

    public void ShowResult(string text) => _result.Text = text;
}
