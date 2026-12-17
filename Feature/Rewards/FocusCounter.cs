using System.Runtime.InteropServices;
using Godot;

public partial class FocusCounter : Node
{
    [Signal] public delegate void TickedEventHandler(string status);

    private const uint IdleLimitMs = 30_000; // 30 seconds

    [StructLayout(LayoutKind.Sequential)]
    private struct LastInputInfo
    {
        public uint Size;
        public uint Time;
    }

    [DllImport("user32.dll")]
    private static extern bool GetLastInputInfo(ref LastInputInfo info);

    public AppCategory Category { get; set; } = AppCategory.Neutral;

    public override void _Ready()
    {
        var timer = new Timer { WaitTime = 1.0, Autostart = true };
        timer.Timeout += Tick;
        AddChild(timer);
    }

    private void Tick()
    {
        string status = IsIdle() ? "Away" : Category.ToString();
        EmitSignal(SignalName.Ticked, status);
    }

    private static bool IsIdle()
    {
        var info = new LastInputInfo { Size = (uint)Marshal.SizeOf<LastInputInfo>() };
        if (!GetLastInputInfo(ref info)) return false;
        return unchecked((uint)System.Environment.TickCount - info.Time) >= IdleLimitMs;
    }
}