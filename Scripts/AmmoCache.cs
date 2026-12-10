using Godot;

public partial class AmmoCache : Node2D
{
    private bool _searched;
    private Polygon2D _crate = null!;
    private Label _statusLabel = null!;

    public override void _Ready()
    {
        AddToGroup("interactables");
        _crate = GetNode<Polygon2D>("Crate");
        _statusLabel = GetNode<Label>("StatusLabel");
    }

    public void Interact(PlayerController player)
    {
        if (_searched || player == null || !GodotObject.IsInstanceValid(player))
            return;

        _searched = true;
        player.AddReserveAmmo(24);
        _crate.Modulate = new Color(0.42f, 0.48f, 0.43f, 1.0f);
        _statusLabel.Text = "EMPTY";
        _statusLabel.Modulate = new Color(0.55f, 0.60f, 0.55f, 1.0f);
    }
}
