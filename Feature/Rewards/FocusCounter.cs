using System;
using System.Runtime.InteropServices;
using Godot;

public partial class FocusCounter : Node
{
    [Signal] public delegate void TickedEventHandler(string category, int focusSeconds);

    private const uint IdleLimitMs = 30_000; // 3 minutes

    [StructLayout(LayoutKind.Sequential)]
    private struct LastInputInfo
    {
        public uint Size;
        public uint Time;
    }

    [DllImport("user32.dll")]
    private static extern bool GetLastInputInfo(ref LastInputInfo info);

    public AppCategory Category { get; set; } = AppCategory.Neutral;

    private int _focusSeconds;

    public override void _Ready()
    {
        var timer = new Timer { WaitTime = 1.0, Autostart = true };
        timer.Timeout += Tick;
        AddChild(timer);
    }

    private void Tick()
    {
        bool idle = IsIdle();
        if (Category == AppCategory.Work && !idle) _focusSeconds++;

        string status = idle ? "Away" : Category.ToString();
        EmitSignal(SignalName.Ticked, status, _focusSeconds);
    }

    private static bool IsIdle()
    {
        var info = new LastInputInfo { Size = (uint)Marshal.SizeOf<LastInputInfo>() };
        if (!GetLastInputInfo(ref info)) return false;
        return unchecked((uint)System.Environment.TickCount - info.Time) >= IdleLimitMs;
    }
}