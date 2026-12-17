using System;
using System.Linq;
using System.Text.RegularExpressions;

public enum AppCategory { Neutral, Work, Distraction }

public static class AppClassifier
{
    private static readonly string[] Browsers = { "chrome", "msedge", "firefox", "brave" };

    // Process names: matched from the start, ignoring case
    private static readonly string[] WorkApps =
        { "Code", "Godot", "EXCEL", "blender", "Aseprite", "Unity", "ChatGPT", "Claude" };

    private static readonly string[] DistractionApps =
        { "VALORANT", "RiotClient", "Riot Client", "steam", "League of Legends",
          "deadlock", "P3R", "P4G", "P5R", "Persona", "Discord" };

    // Browser tab titles: matched as whole words
    private static readonly string[] WorkSites =
        { "VS Code", "Godot", "Agate", "Spreadsheet", "Google Sheets", "Blender",
          "Aseprite", "Unity", "Gemini", "ChatGPT", "Claude", "UPI" };

    private static readonly string[] DistractionSites =
        { "YouTube", "Instagram", "TikTok", "Valorant", "Steam", "TFT",
          "Deadlock", "Persona", "Discord" };

    public static AppCategory Classify(string processName, string title)
    {
        if (Browsers.Contains(processName, StringComparer.OrdinalIgnoreCase))
        {
            // Distraction first, so "Unity memes - YouTube" is not Work
            if (IsX(title) || DistractionSites.Any(k => HasWord(title, k)))
                return AppCategory.Distraction;

            return WorkSites.Any(k => HasWord(title, k)) ? AppCategory.Work : AppCategory.Neutral;
        }

        if (DistractionApps.Any(a => StartsWith(processName, a))) return AppCategory.Distraction;
        if (WorkApps.Any(a => StartsWith(processName, a))) return AppCategory.Work;
        return AppCategory.Neutral;
    }

    private static bool StartsWith(string text, string start) =>
        text.StartsWith(start, StringComparison.OrdinalIgnoreCase);

    private static bool HasWord(string title, string word) =>
        Regex.IsMatch(title, $@"\b{Regex.Escape(word)}\b", RegexOptions.IgnoreCase);

    // The X site uses titles like "Home / X"
    private static bool IsX(string title) => Regex.IsMatch(title, @"/ X(\s[-–—]|$)");
}