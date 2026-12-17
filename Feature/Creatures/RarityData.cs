using Godot;

[GlobalClass]
public partial class RarityData : Resource
{
    [Export] public string DisplayName { get; set; }
    [Export] public float DropWeight { get; set; }
    [Export] public bool CountsForPity { get; set; }
}
