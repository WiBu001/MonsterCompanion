# MonsterCompanion: Technical Design Document (v0.1)

## Stack and targets

- Godot 4 (.NET edition), C#, .NET SDK.
- Windows 10 and 11, fully offline.
- Under 3% CPU and 200 MB of memory while running (a target, to be measured).

## Architecture

One process. The tracker sends events and the other modules react.

| Module | Job | How |
| --- | --- | --- |
| Tracker | Foreground app and idle time, every second | GetForegroundWindow, GetWindowThreadProcessId, GetLastInputInfo |
| Lock and full screen | Pause or hide | SessionSwitch event, SHQueryUserNotificationState |
| Rewards | Sessions, gems, daily cap, streak | Plain C#, testable without the game |
| Mascot | Animation state, click and drag | State machine fed by the tracker |
| Game | Hot spring café, collection, evolution, gacha | Godot scenes |
| Windows | Floating windows | Native subwindows: borderless, transparent, always on top, unfocusable |
| Save | Settings and progress | JSON file, written to a temporary file then swapped in |

## Rules

- Record app names and durations only. Never keystrokes, screenshots or file contents.
- MonsterCompanion's own windows do not count as an app switch.
- If an app's name cannot be read, treat it as Neutral.
- Hide all windows while another app is full screen.
- A press under 300 ms is a click. A longer press, or moving over 6 px, is a drag.
- Windows remember their position and return on screen if the monitor changes.
- Progress must survive a crash or restart.

## Saved data

App categories, excluded apps, daily focus totals, streak, gems, pity count, café coins, gifts, decorations, owned creatures and shards, window positions.

## First prototype

1. A borderless, transparent, always-on-top window that can be dragged.
2. Clicking it does not take focus from the app you are typing in.
3. It shows the current app's name, updated every second.

This is the biggest technical risk. If it cannot be done cleanly in Godot, reconsider WPF.
