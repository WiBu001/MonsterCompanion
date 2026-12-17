using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class CafeWindow : Window
{
    private readonly Dictionary<string, Resident> _residents = new();
    private Node2D _world;
    private string _status = "Neutral";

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
        _world = new Node2D();
        AddChild(_world);
        _world.AddChild(new CafeBackground());

        WindowInput += OnWindowInput;
        CloseRequested += Hide;
    }

    public void Open(SaveData data)
    {
        Rect2I screen = DisplayServer.ScreenGetUsableRect();
        Position = screen.End - Size - new Vector2I(270, 12);
        Refresh(data);
        Show();
    }

    // Adds newly pulled creatures and removes ones no longer owned
    public void Refresh(SaveData data)
    {
        foreach (string id in _residents.Keys.Where(id => !data.Creatures.ContainsKey(id)).ToList())
        {
            _residents[id].QueueFree();
            _residents.Remove(id);
        }

        foreach (CreatureData creature in CreatureLibrary.All)
        {
            if (!data.Creatures.ContainsKey(creature.Id) || _residents.ContainsKey(creature.Id)) continue;

            var resident = new Resident { Creature = creature, Status = _status };
            _residents[creature.Id] = resident;
            _world.AddChild(resident);
        }

        // Spread everyone across the pool
        int i = 0;
        foreach (Resident resident in _residents.Values)
            resident.HomeX = 360f * ++i / (_residents.Count + 1);
    }

    public void SetStatus(string status)
    {
        _status = status;
        foreach (Resident resident in _residents.Values) resident.Status = status;

        // Dim the lights when you're away
        _world.Modulate = status == "Away" ? new Color(0.55f, 0.55f, 0.7f) : Colors.White;
    }

    private void OnWindowInput(InputEvent @event)
    {
        if (@event is not InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } click) return;

        // Topmost first
        _world.GetChildren().OfType<IInteractable>().Reverse()
            .FirstOrDefault(item => item.Contains(click.Position))?.Interact();
    }
}
