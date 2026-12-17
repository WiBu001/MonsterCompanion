using System;
using System.Linq;

public static class Gacha
{
    public const int Cost = 100;
    private const int PityLimit = 30;

    // Returns the dialogue line to show
    public static string Pull(SaveData data)
    {
        if (data.Gems < Cost) return $"Need {Cost - data.Gems} more gems";
        if (CreatureLibrary.All.Count == 0) return "No creatures found";

        data.Gems -= Cost;
        data.PullsSinceEpic++;

        // Pick a rarity by weight, then a creature of that rarity
        var rarities = CreatureLibrary.All.Select(c => c.Rarity).Distinct().ToList();

        if (data.PullsSinceEpic >= PityLimit && rarities.Any(r => r.CountsForPity))
            rarities = rarities.Where(r => r.CountsForPity).ToList();

        double roll = Random.Shared.NextDouble() * rarities.Sum(r => r.DropWeight);
        var rarity = rarities[^1];
        foreach (var candidate in rarities)
        {
            roll -= candidate.DropWeight;
            if (roll < 0) { rarity = candidate; break; }
        }

        var pool = CreatureLibrary.All.Where(c => c.Rarity == rarity).ToList();
        CreatureData creature = pool[Random.Shared.Next(pool.Count)];

        if (rarity.CountsForPity) data.PullsSinceEpic = 0;

        // The value is the number of shards from duplicates
        if (data.Creatures.TryGetValue(creature.Id, out int shards))
        {
            data.Creatures[creature.Id] = shards + 1;
            return $"{creature.DisplayName} again! +1 shard";
        }

        data.Creatures[creature.Id] = 0;
        return $"New: {creature.DisplayName}!";
    }
}
