using System;

public static class Gacha
{
    public const int Cost = 100;
    private const int PityLimit = 30;

    // Placeholders, one per rarity. These move to .tres files later.
    private const string Common = "Embi";
    private const string Rare = "Ripple";
    private const string Epic = "Sprig";

    // Returns the dialogue line to show
    public static string Pull(SaveData data)
    {
        if (data.Gems < Cost) return $"Need {Cost - data.Gems} more gems";
        data.Gems -= Cost;
        data.PullsSinceEpic++;

        int roll = Random.Shared.Next(100); // 0 to 99
        string creature;
        if (data.PullsSinceEpic >= PityLimit || roll < 5) creature = Epic;       // 5%
        else if (roll < 30) creature = Rare;                                     // 25%
        else creature = Common;                                                  // 70%

        if (creature == Epic) data.PullsSinceEpic = 0;

        // The value is the number of shards from duplicates
        if (data.Creatures.TryGetValue(creature, out int shards))
        {
            data.Creatures[creature] = shards + 1;
            return $"{creature} again! +1 shard";
        }

        data.Creatures[creature] = 0;
        return $"New: {creature}!";
    }
}
