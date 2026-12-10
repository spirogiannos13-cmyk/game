using Godot;

public partial class DamageableTarget : StaticBody2D
{
    [Export] public float MaxHealth { get; set; } = 100.0f;

    private float _health;
    private Label _healthLabel = null!;
    private Polygon2D _body = null!;

    public override void _Ready()
    {
        _health = MaxHealth;
        _healthLabel = GetNode<Label>("HealthLabel");
        _body = GetNode<Polygon2D>("Body");
        UpdateHealthLabel();
    }

    public void TakeDamage(float damage)
    {
        if (damage <= 0.0f || _health <= 0.0f)
            return;

        _health = Mathf.Max(0.0f, _health - damage);
        _body.Modulate = new Color(1.0f, 0.48f, 0.42f, 1.0f);
        UpdateHealthLabel();

        SceneTreeTimer flashTimer = GetTree().CreateTimer(0.09);
        flashTimer.Timeout += () =>
        {
            if (IsInsideTree() && _health > 0.0f)
                _body.Modulate = Colors.White;
        };

        if (_health <= 0.0f)
        {
            _healthLabel.Text = "TARGET DOWN";
            CollisionLayer = 0;
            CollisionMask = 0;
            SceneTreeTimer removeTimer = GetTree().CreateTimer(0.45);
            removeTimer.Timeout += () => QueueFree();
        }
    }

    private void UpdateHealthLabel()
    {
        _healthLabel.Text = $"TEST TARGET\n{_health:0} HP";
    }
}
