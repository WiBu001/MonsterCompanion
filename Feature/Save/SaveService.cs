using System.IO;
using System.Text.Json;
using Godot;

public static class SaveService
{
    private static string FilePath => ProjectSettings.GlobalizePath("user://save.json");

    public static SaveData Load()
    {
        if (!File.Exists(FilePath)) return new SaveData();

        try
        {
            return JsonSerializer.Deserialize<SaveData>(File.ReadAllText(FilePath)) ?? new SaveData();
        }
        catch (JsonException)
        {
            // Keep the broken file so it can be recovered
            File.Copy(FilePath, FilePath + ".broken", true);
            GD.PushWarning("Save file was unreadable. Starting fresh.");
            return new SaveData();
        }
    }

    public static void Save(SaveData data)
    {
        // Write to a temporary file first, so a crash can't leave half a save
        string temp = FilePath + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(data));
        File.Move(temp, FilePath, true);
    }
}