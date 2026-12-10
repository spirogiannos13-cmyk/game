using Godot;

public partial class ZombieWalker : CharacterBody2D
{
    private const float GridCellSize = 40.0f;
    private const float GridObstaclePadding = 20.0f;
    private const int GridWidth = 60;
    private const int GridHeight = 40;
    private static readonly Vector2 GridOrigin = new(-1200.0f, -800.0f);
    private AStarGrid2D _navigationGrid = null!;
    private bool _navigationGridReady;

    [Export] public float MaxHealth { get; set; } = 100.0f;
    [Export] public float MoveSpeed { get; set; } = 72.0f;
    [Export] public float DetectionRange { get; set; } = 620.0f;
    [Export] public float AttackRange { get; set; } = 34.0f;
    [Export] public float AttackDamage { get; set; } = 10.0f;
    [Export] public float AttackCooldown { get; set; } = 1.1f;
    [Export] public float PathRefreshInterval { get; set; } = 0.35f;
    [Export] public int ExperienceReward { get; set; } = 35;

    private PlayerController _player = null!;
    private Node2D _visuals = null!;
    private Polygon2D _body = null!;
    private Label _healthLabel = null!;
    private float _health;
    private float _pathRefreshTimer;
    private ulong _nextAttackTime;
    private bool _isDead;
    private Vector2[] _path = System.Array.Empty<Vector2>();
    private int _pathIndex;
    private Vector2I _lastGoalCell = new(-1, -1);

    public override void _Ready()
    {
        AddToGroup("enemies");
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
            _path = System.Array.Empty<Vector2>();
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
            Vector2 waypoint = GetNextWaypoint(_player.GlobalPosition, (float)delta);
            Vector2 direction = waypoint - GlobalPosition;
            Velocity = direction.LengthSquared() > 4.0f
                ? direction.Normalized() * MoveSpeed
                : Vector2.Zero;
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
            if (_player != null && GodotObject.IsInstanceValid(_player))
                _player.AddExperience(ExperienceReward);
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

    private Vector2 GetNextWaypoint(Vector2 target, float delta)
    {
        EnsureNavigationGrid();

        if (!_navigationGridReady || _navigationGrid == null)
            return target;

        _pathRefreshTimer -= delta;
        Vector2I goalCell = WorldToCell(target);

        if (_path.Length == 0 || _pathRefreshTimer <= 0.0f || goalCell != _lastGoalCell)
        {
            _path = BuildPath(GlobalPosition, target);
            _pathIndex = _path.Length > 1 ? 1 : 0;
            _lastGoalCell = goalCell;
            _pathRefreshTimer = PathRefreshInterval;
        }

        while (_pathIndex < _path.Length - 1 &&
               GlobalPosition.DistanceTo(_path[_pathIndex]) < 18.0f)
        {
            _pathIndex++;
        }

        return _path.Length > 0 ? _path[_pathIndex] : GlobalPosition;
    }

    private void EnsureNavigationGrid()
    {
        if (_navigationGridReady)
            return;

        AStarGrid2D grid = new()
        {
            Region = new Rect2I(0, 0, GridWidth, GridHeight),
            CellSize = new Vector2(GridCellSize, GridCellSize),
            Offset = GridOrigin,
            DiagonalMode = AStarGrid2D.DiagonalModeEnum.OnlyIfNoObstacles
        };
        grid.Update();

        CircleShape2D clearanceShape = new() { Radius = GridObstaclePadding };
        PhysicsShapeQueryParameters2D query = new()
        {
            Shape = clearanceShape,
            CollisionMask = 1,
            CollideWithAreas = false,
            Exclude = new Godot.Collections.Array<Rid> { _player.GetRid() }
        };

        // Build once from the static world collision on layer 1.
        World2D world = GetWorld2D();
        PhysicsDirectSpaceState2D spaceState = world.DirectSpaceState;
        for (int y = 0; y < GridHeight; y++)
        {
            for (int x = 0; x < GridWidth; x++)
            {
                Vector2I cell = new(x, y);
                query.Transform = new Transform2D(0.0f, CellToWorld(cell));
                if (spaceState.IntersectShape(query, 1).Count > 0)
                    grid.SetPointSolid(cell, true);
            }
        }

        _navigationGrid = grid;
        _navigationGridReady = true;
    }

    private Vector2[] BuildPath(Vector2 from, Vector2 to)
    {
        if (_navigationGrid == null)
            return System.Array.Empty<Vector2>();

        Vector2I startCell = FindNearestWalkableCell(WorldToCell(from));
        Vector2I goalCell = FindNearestWalkableCell(WorldToCell(to));

        if (startCell.X < 0 || goalCell.X < 0)
            return System.Array.Empty<Vector2>();

        return _navigationGrid.GetPointPath(startCell, goalCell);
    }

    private Vector2I FindNearestWalkableCell(Vector2I origin)
    {
        if (_navigationGrid == null)
            return new Vector2I(-1, -1);

        if (_navigationGrid.IsInBoundsv(origin) && !_navigationGrid.IsPointSolid(origin))
            return origin;

        Vector2I bestCell = new(-1, -1);
        int bestDistanceSquared = int.MaxValue;
        const int searchRadius = 8;

        for (int y = -searchRadius; y <= searchRadius; y++)
        {
            for (int x = -searchRadius; x <= searchRadius; x++)
            {
                Vector2I candidate = origin + new Vector2I(x, y);
                if (!_navigationGrid.IsInBoundsv(candidate) || _navigationGrid.IsPointSolid(candidate))
                    continue;

                int distanceSquared = x * x + y * y;
                if (distanceSquared < bestDistanceSquared)
                {
                    bestDistanceSquared = distanceSquared;
                    bestCell = candidate;
                }
            }
        }

        return bestCell;
    }

    private static Vector2I WorldToCell(Vector2 position)
    {
        return new Vector2I(
            Mathf.Clamp((int)Mathf.Floor((position.X - GridOrigin.X) / GridCellSize), 0, GridWidth - 1),
            Mathf.Clamp((int)Mathf.Floor((position.Y - GridOrigin.Y) / GridCellSize), 0, GridHeight - 1));
    }

    private static Vector2 CellToWorld(Vector2I cell)
    {
        return GridOrigin + new Vector2((cell.X + 0.5f) * GridCellSize, (cell.Y + 0.5f) * GridCellSize);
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
