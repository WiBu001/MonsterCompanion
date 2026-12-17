using Godot;

public partial class TeamWindow : Window
{
    private VBoxContainer _list;

    public TeamWindow()
    {
        Title = "Team";
        Size = new Vector2I(320, 200);
        MinSize = Size;
        MaxSize = Size;
        Unresizable = true;
        MaximizeDisabled = true;
        MinimizeDisabled = true;
        Visible = false;
        AlwaysOnTop = true;
    }

    public override void _Ready()
    {
        var background = new PanelContainer();
        background.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        AddChild(background);

        _list = new VBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        background.AddChild(_list);

        CloseRequested += Hide;
    }

    public void Open(SaveData data)
    {
        Rect2I screen = DisplayServer.ScreenGetUsableRect();
        // Slightly left of center, so it doesn't cover the Gacha window
        Position = screen.Position + (screen.Size - Size) / 2 - new Vector2I(300, 0);
        Refresh(data);
        Show();
    }

    public void Refresh(SaveData data)
    {
        foreach (Node child in _list.GetChildren()) child.QueueFree();

        int owned = 0;
        foreach (CreatureData creature in CreatureLibrary.All)
        {
            string text = "???";
            if (data.Creatures.TryGetValue(creature.Id, out int shards))
            {
                owned++;
                text = $"{creature.DisplayName} ({creature.Element}, {creature.Rarity.DisplayName})  shards: {shards}";
            }

            _list.AddChild(new Label { Text = text, HorizontalAlignment = HorizontalAlignment.Center });
        }

        _list.AddChild(new Label
        {
            Text = $"Collected {owned} / {CreatureLibrary.All.Count}",
            HorizontalAlignment = HorizontalAlignment.Center
        });
    }
}
