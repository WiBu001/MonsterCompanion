using Godot;

public enum Element { Fire, Water, Plant }

[GlobalClass]
public partial class CreatureData : Resource
{
    [Export] public string Id { get; set; }          // used in the save file, never change it
    [Export] public string DisplayName { get; set; }
    [Export] public Element Element { get; set; }
    [Export] public RarityData Rarity { get; set; }
    [Export] public int Attack { get; set; }
    [Export] public int Health { get; set; }
}
