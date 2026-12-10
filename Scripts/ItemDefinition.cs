using Godot;

[GlobalClass]
public partial class ItemDefinition : Resource
{
    [Export] public string ItemId { get; set; } = "unknown";
    [Export] public string DisplayName { get; set; } = "Unknown Item";
    [Export] public string Category { get; set; } = "Supplies";
    [Export(PropertyHint.MultilineText)] public string Description { get; set; } = "";
    [Export] public bool Stackable { get; set; } = true;
    [Export] public int MaxStackSize { get; set; } = 99;
}
