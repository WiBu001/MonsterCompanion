using Godot;

public partial class Resident : Node2D, IInteractable
{
    private const float WaterLine = 130f;
    private const float HeartSeconds = 1.5f;

    public CreatureData Creature { get; set; }
    public float HomeX { get; set; }
    public string Status { get; set; } = "Neutral";

    private AnimatedSprite2D _sprite;
    private Node2D _overlay; // drawn on top of the sprite
    private float _time;
    private float _heartTime = HeartSeconds;

    private bool Asleep => Status == "Away";

    public override void _Ready()
    {
        SpriteFrames frames = Creature.Frames ?? FramesFromSheet();
        if (frames != null) AddSprite(frames);

        _overlay = new Node2D();
        _overlay.Draw += DrawOverlay;
        AddChild(_overlay);

        _time = GD.Randf() * 10; // so residents don't move in step
        Position = new Vector2(HomeX, WaterLine);
    }

    public override void _Process(double delta)
    {
        _time += (float)delta;
        _heartTime += (float)delta;

        (float speed, float drift) = Status switch
        {
            "Work" => (1.2f, 6f),
            "Neutral" => (2.4f, 18f),
            "Distraction" => (0.6f, 3f),
            _ => (0.5f, 0f)
        };
        Position = new Vector2(
            HomeX + Mathf.Sin(_time * speed * 0.4f) * drift,
            WaterLine + Mathf.Sin(_time * speed) * 4);

        PlayAnimation();
        QueueRedraw();
        _overlay.QueueRedraw();
    }

    public bool Contains(Vector2 point) => point.DistanceTo(Position) <= 28;

    public void Interact() => _heartTime = 0;

    // Placeholder circle, only for creatures without art
    public override void _Draw()
    {
        if (_sprite != null) return;

        var ink = new Color("24303f");
        DrawCircle(Vector2.Zero, 24, Creature.Color);
        foreach (float side in new[] { -8f, 8f })
        {
            var eye = new Vector2(side, -6);
            if (Asleep) DrawLine(eye - new Vector2(4, 0), eye + new Vector2(4, 0), ink, 2);
            else DrawCircle(eye, 3, ink);
        }
    }

    // Builds animations from Assets/Creatures/<id>.png: frames 1-4 idle, 5-6 sleep
    private SpriteFrames FramesFromSheet()
    {
        string path = $"res://Assets/Creatures/{Creature.Id.ToLower()}.png";
        if (!ResourceLoader.Exists(path)) return null;

        var sheet = GD.Load<Texture2D>(path);
        float width = sheet.GetWidth() / 6f;
        var frames = new SpriteFrames();

        void Add(string name, int first, int count, float fps)
        {
            frames.AddAnimation(name);
            frames.SetAnimationSpeed(name, fps);
            for (int i = first; i < first + count; i++)
            {
                var region = new Rect2(i * width, 0, width, sheet.GetHeight());
                frames.AddFrame(name, new AtlasTexture { Atlas = sheet, Region = region });
            }
        }

        Add("idle", 0, 4, 4f);
        Add("sleep", 4, 2, 1.5f);
        return frames;
    }

    private void AddSprite(SpriteFrames frames)
    {
        Vector2 size = frames.GetFrameTexture("idle", 0).GetSize();
        int scale = Mathf.Max(1, (int)(64 / size.X));

        _sprite = new AnimatedSprite2D
        {
            SpriteFrames = frames,
            Centered = false,
            Offset = new Vector2(-size.X / 2, -size.Y),
            Position = new Vector2(0, 12),
            Scale = new Vector2(scale, scale),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest
        };
        AddChild(_sprite);
    }

    private void PlayAnimation()
    {
        if (_sprite == null) return;

        string wanted = Asleep && _sprite.SpriteFrames.HasAnimation("sleep") ? "sleep" : "idle";
        if (_sprite.Animation != wanted || !_sprite.IsPlaying()) _sprite.Play(wanted);
    }

    private void DrawOverlay()
    {
        _overlay.DrawRect(new Rect2(-30, 6, 60, 22), new Color("7fc8d0d0")); // water

        if (Asleep) Text("z", new Vector2(8, -24), 20);
        Text(Creature.DisplayName, new Vector2(-40, 196 - Position.Y), 80);

        if (_heartTime >= HeartSeconds) return;

        var at = new Vector2(0, -48 - _heartTime * 15);
        var pink = new Color("e8577a");
        _overlay.DrawCircle(at + new Vector2(-4, 0), 5, pink);
        _overlay.DrawCircle(at + new Vector2(4, 0), 5, pink);
        _overlay.DrawColoredPolygon(
            new[] { at + new Vector2(-9, 1), at + new Vector2(9, 1), at + new Vector2(0, 11) }, pink);
    }

    private void Text(string text, Vector2 at, float width) =>
        _overlay.DrawString(ThemeDB.FallbackFont, at, text, HorizontalAlignment.Center, width, 14, new Color("24303f"));
}
