using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class CafeWindow : Window
{
    private const float WaterLine = 130f;

    private Control _scene;
    private List<CreatureData> _residents = new();
    private string _status = "Neutral";
    private float _time;

    public CafeWindow()
    {
        Title = "Hot Spring Café";
        Size = new Vector2I(360, 220);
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
        _scene = new Control { TextureFilter = CanvasItem.TextureFilterEnum.Nearest }; // sharp pixels
        _scene.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _scene.Draw += DrawScene;
        AddChild(_scene);

        CloseRequested += Hide;
    }

    public void Open(SaveData data)
    {
        Rect2I screen = DisplayServer.ScreenGetUsableRect();
        // Bottom right, leaving room for Pip
        Position = screen.End - Size - new Vector2I(270, 12);
        Refresh(data);
        Show();
    }

    public void Refresh(SaveData data)
    {
        _residents = CreatureLibrary.All.Where(c => data.Creatures.ContainsKey(c.Id)).ToList();
    }

    public void SetStatus(string status) => _status = status;

    public override void _Process(double delta)
    {
        if (!Visible) return;

        _time += (float)delta;
        _scene.QueueRedraw();
    }

    private void DrawScene()
    {
        bool asleep = _status == "Away";

        // Sky and pool
        _scene.DrawRect(new Rect2(0, 0, 360, 220), new Color("f6dcc0"));
        _scene.DrawSetTransform(new Vector2(180, 150), 0, new Vector2(1, 0.4f));
        _scene.DrawCircle(Vector2.Zero, 175, new Color("8d8078"));
        _scene.DrawCircle(Vector2.Zero, 163, new Color("7fc8d0"));
        _scene.DrawSetTransform(Vector2.Zero);

        // How lively the residents are
        (float speed, float drift) = _status switch
        {
            "Work" => (1.2f, 6f),
            "Neutral" => (2.4f, 18f),
            "Distraction" => (0.6f, 3f),
            _ => (0.5f, 0f)
        };

        for (int i = 0; i < _residents.Count; i++)
        {
            float x = 360f * (i + 1) / (_residents.Count + 1) + Mathf.Sin(_time * speed * 0.4f + i * 2) * drift;
            float y = WaterLine + Mathf.Sin(_time * speed + i) * 4;
            DrawResident(_residents[i], new Vector2(x, y), asleep);
        }

        if (_residents.Count == 0) Text("Pull a creature to move in", new Vector2(0, 60), 360);
        if (asleep) _scene.DrawRect(new Rect2(0, 0, 360, 220), new Color(0.05f, 0.05f, 0.2f, 0.45f));
    }

    private void DrawResident(CreatureData creature, Vector2 at, bool asleep)
    {
        if (!DrawSprite(creature, at, asleep)) DrawPlaceholder(creature, at, asleep);

        // Water covering the lower half
        _scene.DrawRect(new Rect2(at.X - 30, at.Y + 6, 60, 22), new Color("7fc8d0d0"));

        if (asleep) Text("z", at + new Vector2(18, -24), 20);
        Text(creature.DisplayName, new Vector2(at.X - 40, 196), 80);
    }

    // Sheet layout: one row, frames 1-4 idle, frames 5-6 sleep
    private bool DrawSprite(CreatureData creature, Vector2 at, bool asleep)
    {
        string path = $"res://Assets/Creatures/{creature.Id.ToLower()}.png";
        if (!ResourceLoader.Exists(path)) return false;

        var sheet = GD.Load<Texture2D>(path);
        float width = sheet.GetWidth() / 6f;
        float height = sheet.GetHeight();

        int frame = asleep ? 4 + (int)(_time * 1.5f) % 2 : (int)(_time * 4) % 4;

        // Whole-number scaling keeps pixel art crisp
        int scale = Mathf.Max(1, (int)(64 / width));
        var size = new Vector2(width, height) * scale;
        var target = new Rect2((at + new Vector2(-size.X / 2, 12 - size.Y)).Round(), size);

        _scene.DrawTextureRectRegion(sheet, target, new Rect2(frame * width, 0, width, height));
        return true;
    }

    private void DrawPlaceholder(CreatureData creature, Vector2 at, bool asleep)
    {
        Color color = creature.Id switch
        {
            "Embi" => new Color("ef6a3a"),
            "Ripple" => new Color("4a9fe0"),
            "Sprig" => new Color("4fae72"),
            _ => new Color("c58be0")
        };
        var ink = new Color("24303f");

        _scene.DrawCircle(at, 24, color);
        foreach (float side in new[] { -8f, 8f })
        {
            Vector2 eye = at + new Vector2(side, -6);
            if (asleep) _scene.DrawLine(eye - new Vector2(4, 0), eye + new Vector2(4, 0), ink, 2);
            else _scene.DrawCircle(eye, 3, ink);
        }
    }

    private void Text(string text, Vector2 at, float width) =>
        _scene.DrawString(ThemeDB.FallbackFont, at, text, HorizontalAlignment.Center, width, 14, new Color("24303f"));
}