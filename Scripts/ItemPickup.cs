using Godot;

public partial class ItemPickup : Node2D
{
    [Export] public ItemDefinition Definition { get; set; } = null!;
    [Export] public int Quantity { get; set; } = 1;

    public override void _Ready()
    {
        AddToGroup("interactables");
    }

    public string GetPrompt()
    {
        if (Definition == null)
            return "E  -  PICK UP ITEM";

        return $"E  -  PICK UP {Definition.DisplayName.ToUpper()}  x{Quantity}";
    }

    public void Interact(PlayerController player)
    {
        if (Definition == null || Quantity <= 0 || player == null || !GodotObject.IsInstanceValid(player))
            return;

        player.AddItem(Definition.ItemId, Definition.DisplayName, Quantity);
        QueueFree();
    }
}
