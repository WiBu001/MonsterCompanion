using System.Collections.Generic;

public class SaveData
{
    public int Gems { get; set; }
    public string Date { get; set; } = "";
    public int TodaySeconds { get; set; }
    public bool FirstSessionDone { get; set; }
    public int PullsSinceEpic { get; set; }
    public Dictionary<string, int> Creatures { get; set; } = new();
}
