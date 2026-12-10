using Godot;

public partial class PlayerController : CharacterBody2D
{
    [Export]
    public float MoveSpeed { get; set; } = 220.0f;

    private Node2D _aimPivot = null!;

    public override void _Ready()
    {
        _aimPivot = GetNode<Node2D>("AimPivot");
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 inputDirection = Input.GetVector(
            "move_left",
            "move_right",
            "move_up",
            "move_down"
        );

        Velocity = inputDirection * MoveSpeed;
        MoveAndSlide();
    }

    public override void _Process(double delta)
    {
        Vector2 directionToMouse = GetGlobalMousePosition() - GlobalPosition;

        if (directionToMouse.LengthSquared() > 0.001f)
        {
            _aimPivot.GlobalRotation = directionToMouse.Angle();
        }
    }
}
