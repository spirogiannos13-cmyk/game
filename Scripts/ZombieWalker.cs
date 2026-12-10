using Godot;

public partial class ZombieWalker : CharacterBody2D
{
    [Export] public float MaxHealth { get; set; } = 100.0f;
    [Export] public float MoveSpeed { get; set; } = 72.0f;
    [Export] public float DetectionRange { get; set; } = 620.0f;
    [Export] public float AttackRange { get; set; } = 34.0f;
    [Export] public float AttackDamage { get; set; } = 10.0f;
    [Export] public float AttackCooldown { get; set; } = 1.1f;

    private PlayerController _player = null!;
    private Node2D _visuals = null!;
    private Polygon2D _body = null!;
    private Label _healthLabel = null!;
    private float _health;
    private ulong _nextAttackTime;
    private bool _isDead;

    public override void _Ready()
    {
        _health = MaxHealth;
        _visuals = GetNode<Node2D>("Visuals");
        _body = GetNode<Polygon2D>("Visuals/Body");
        _healthLabel = GetNode<Label>("HealthLabel");

        foreach (Node candidate in GetTree().GetNodesInGroup("player"))
        {
            if (candidate is PlayerController player)
            {
                _player = player;
                break;
            }
        }

        UpdateHealthLabel();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_isDead || _player == null || !GodotObject.IsInstanceValid(_player) || _player.IsDead)
        {
            Velocity = Vector2.Zero;
            return;
        }

        Vector2 toPlayer = _player.GlobalPosition - GlobalPosition;
        float distance = toPlayer.Length();

        if (distance > DetectionRange)
        {
            Velocity = Vector2.Zero;
            MoveAndSlide();
            return;
        }

        if (distance > 0.01f)
            _visuals.GlobalRotation = toPlayer.Angle();

        if (distance <= AttackRange)
        {
            Velocity = Vector2.Zero;
            TryAttack();
        }
        else
        {
            Velocity = toPlayer.Normalized() * MoveSpeed;
        }

        MoveAndSlide();
    }

    public void TakeDamage(float damage)
    {
        if (_isDead || damage <= 0.0f)
            return;

        _health = Mathf.Max(0.0f, _health - damage);
        _body.Modulate = new Color(1.0f, 0.45f, 0.38f, 1.0f);
        UpdateHealthLabel();

        SceneTreeTimer flashTimer = GetTree().CreateTimer(0.10);
        flashTimer.Timeout += () =>
        {
            if (IsInsideTree() && !_isDead)
                _body.Modulate = Colors.White;
        };

        if (_health <= 0.0f)
        {
            _isDead = true;
            Velocity = Vector2.Zero;
            CollisionLayer = 0;
            CollisionMask = 0;
            _healthLabel.Text = "WALKER DOWN";
            SceneTreeTimer removeTimer = GetTree().CreateTimer(0.55);
            removeTimer.Timeout += () =>
            {
                if (IsInstanceValid(this))
                    QueueFree();
            };
        }
    }

    private void TryAttack()
    {
        ulong now = Time.GetTicksMsec();
        if (now < _nextAttackTime || _player == null || !GodotObject.IsInstanceValid(_player))
            return;

        _nextAttackTime = now + (ulong)(AttackCooldown * 1000.0f);
        _player.TakeDamage(AttackDamage);
    }

    private void UpdateHealthLabel()
    {
        _healthLabel.Text = $"WALKER  {Mathf.CeilToInt(_health):000}";
    }
}
