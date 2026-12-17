using System.Collections.Generic;
using Godot;

public static class CreatureLibrary
{
    private const string Folder = "res://Data/Creatures/";
    private static List<CreatureData> _all;

    public static IReadOnlyList<CreatureData> All => _all ??= Load();

    private static List<CreatureData> Load()
    {
        var list = new List<CreatureData>();

        // ListDirectory also works in exported games
        foreach (string file in ResourceLoader.ListDirectory(Folder))
        {
            if (file.EndsWith(".tres")) list.Add(GD.Load<CreatureData>(Folder + file));
        }
        return list;
    }
}
