using Godot;

public partial class ZombieSpawner : Node2D
{
    private const string WalkerScenePath = "res://Scenes/ZombieWalker.tscn";
    private const int InitialSpawnCount = 2;
    private const int MaxAliveEnemies = 5;
    private const float SpawnInterval = 6.0f;
    private const float MinSpawnDistance = 460.0f;
    private const float MaxSpawnDistance = 620.0f;
    private const float WorldHalfWidth = 1200.0f;
    private const float WorldHalfHeight = 800.0f;
    private const float WorldMargin = 70.0f;

    private PlayerController _player = null!;
    private PackedScene _walkerScene = null!;
    private readonly RandomNumberGenerator _random = new();
    private float _spawnTimer;

    public override void _Ready()
    {
        _random.Randomize();
        _walkerScene = ResourceLoader.Load<PackedScene>(WalkerScenePath);
        if (_walkerScene == null)
        {
            GD.PushError($"ZombieSpawner could not load {WalkerScenePath}");
            SetProcess(false);
            return;
        }

        foreach (Node candidate in GetTree().GetNodesInGroup("player"))
        {
            if (candidate is PlayerController player)
            {
                _player = player;
                break;
            }
        }

        if (_player == null)
        {
            GD.PushError("ZombieSpawner could not find a node in the player group.");
            SetProcess(false);
            return;
        }

        for (int i = 0; i < InitialSpawnCount; i++)
            TrySpawnWalker();

        _spawnTimer = SpawnInterval;
    }

    public override void _Process(double delta)
    {
        if (GetTree().Paused || _player == null || !GodotObject.IsInstanceValid(_player) || _player.IsDead)
            return;

        _spawnTimer -= (float)delta;
        if (_spawnTimer > 0.0f)
            return;

        _spawnTimer = SpawnInterval;
        TrySpawnWalker();
    }

    private void TrySpawnWalker()
    {
        if (_player == null || !GodotObject.IsInstanceValid(_player) || _player.IsDead)
            return;

        if (GetTree().GetNodesInGroup("enemies").Count >= MaxAliveEnemies)
            return;

        if (!TryFindSpawnPosition(out Vector2 spawnPosition))
            return;

        ZombieWalker walker = _walkerScene.Instantiate<ZombieWalker>();
        AddChild(walker);
        walker.GlobalPosition = spawnPosition;
    }

    private bool TryFindSpawnPosition(out Vector2 spawnPosition)
    {
        spawnPosition = Vector2.Zero;
        PhysicsDirectSpaceState2D spaceState = GetWorld2D().DirectSpaceState;

        for (int attempt = 0; attempt < 30; attempt++)
        {
            float angle = _random.RandfRange(0.0f, Mathf.Tau);
            float distance = _random.RandfRange(MinSpawnDistance, MaxSpawnDistance);
            Vector2 candidate = _player.GlobalPosition + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;

            if (Mathf.Abs(candidate.X) > WorldHalfWidth - WorldMargin ||
                Mathf.Abs(candidate.Y) > WorldHalfHeight - WorldMargin)
                continue;

            PhysicsPointQueryParameters2D query = new()
            {
                Position = candidate,
                CollisionMask = 1,
                CollideWithAreas = false,
                Exclude = new Godot.Collections.Array<Rid> { _player.GetRid() }
            };

            if (spaceState.IntersectPoint(query, 1).Count > 0)
                continue;

            bool tooCloseToAnotherEnemy = false;
            foreach (Node enemyNode in GetTree().GetNodesInGroup("enemies"))
            {
                if (enemyNode is Node2D enemy && enemy.GlobalPosition.DistanceTo(candidate) < 100.0f)
                {
                    tooCloseToAnotherEnemy = true;
                    break;
                }
            }

            if (tooCloseToAnotherEnemy)
                continue;

            spawnPosition = candidate;
            return true;
        }

        return false;
    }
}
