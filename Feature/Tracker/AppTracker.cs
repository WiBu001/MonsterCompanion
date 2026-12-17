using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Godot;
using System.Text;

public partial class AppTracker : Node
{
	[Signal] public delegate void AppChangedEventHandler(string processName, string title);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int maxCount);

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

	private string _currentApp = "";

	public override void _Ready()
	{
		var timer = new Timer { WaitTime = 1.0, Autostart = true };
		timer.Timeout += Check;
		AddChild(timer);
	}

	private void Check()
	{
		IntPtr window = GetForegroundWindow();
		if (window == IntPtr.Zero) return;

		GetWindowThreadProcessId(window, out uint processId);

		// Ignore our own window
		if (processId == System.Environment.ProcessId) return;

		string name = GetProcessName((int)processId);

		var buffer = new StringBuilder(256);
		GetWindowText(window, buffer, buffer.Capacity);
		string title = buffer.ToString();

		string current = name + "|" + title;
		if (current == _currentApp) return;

		_currentApp = current;
		EmitSignal(SignalName.AppChanged, name, title);
	}

	private static string GetProcessName(int processId)
	{
		try
		{
			using var process = Process.GetProcessById(processId);
			return process.ProcessName;
		}
		catch (Exception e) when (e is ArgumentException or InvalidOperationException or Win32Exception)
		{
			return "Unknown";
		}
	}
}
