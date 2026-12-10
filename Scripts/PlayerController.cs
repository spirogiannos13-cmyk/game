using System;
using System.Collections.Generic;
using Godot;

public partial class PlayerController : CharacterBody2D
{
    [Export] public float MoveSpeed { get; set; } = 220.0f;
    [Export] public int MagazineSize { get; set; } = 12;
    [Export] public float ShotDamage { get; set; } = 25.0f;
    [Export] public float ShotInterval { get; set; } = 0.28f;
    [Export] public float ReloadDuration { get; set; } = 1.25f;
    [Export] public float MaxHealth { get; set; } = 100.0f;
    [Export] public float MaxStamina { get; set; } = 100.0f;
    [Export] public float SprintSpeedMultiplier { get; set; } = 1.45f;
    [Export] public float StaminaDrainPerSecond { get; set; } = 28.0f;
    [Export] public float StaminaRecoveryPerSecond { get; set; } = 20.0f;
    [Export] public float StaminaRecoveryDelay { get; set; } = 0.75f;
    [Export] public float ExhaustedSpeedMultiplier { get; set; } = 0.75f;
    [Export] public float SprintRecoveryThreshold { get; set; } = 25.0f;

    private Node2D _aimPivot = null!;
    private RayCast2D _shotRay = null!;
    private Line2D _shotTracer = null!;
    private Label _ammoLabel = null!;
    private Label _healthLabel = null!;
    private Label _interactionLabel = null!;
    private Label _staminaLabel = null!;
    private Label _itemLabel = null!;
    private Label _levelLabel = null!;
    private Label _experienceLabel = null!;
    private readonly Dictionary<string, int> _inventoryItems = new();
    private Node2D? _nearbyInteractable;
    private float _health;
    private int _level = 1;
    private int _experience;
    private int _experienceToNextLevel = 100;
    private float _levelUpNoticeTimer;
    private float _stamina;
    private float _staminaRecoveryTimer;
    private bool _isExhausted;
    private bool _isDead;

    public bool IsDead => _isDead;
    private int _ammoInMagazine;
    private int _reserveAmmo = 48;
    private bool _isReloading;
    private ulong _nextShotTime;

    public override void _Ready()
    {
        _aimPivot = GetNode<Node2D>("AimPivot");
        _shotRay = GetNode<RayCast2D>("AimPivot/ShotRay");
        _shotTracer = GetNode<Line2D>("AimPivot/ShotTracer");
        _ammoLabel = GetNode<Label>("CombatHud/AmmoLabel");
        _healthLabel = GetNode<Label>("CombatHud/HealthLabel");
        _interactionLabel = GetNode<Label>("CombatHud/InteractionLabel");
        _staminaLabel = GetNode<Label>("CombatHud/StaminaLabel");
        _itemLabel = GetNode<Label>("CombatHud/ItemLabel");
        _levelLabel = GetNode<Label>("CombatHud/LevelLabel");
        _experienceLabel = GetNode<Label>("CombatHud/ExperienceLabel");
        UpdateItemLabel();
        _ammoInMagazine = MagazineSize;
        _health = MaxHealth;
        _stamina = MaxStamina;
        _shotRay.Enabled = true;
        _shotRay.AddException(this);
        UpdateAmmoLabel();
        UpdateHealthLabel();
        UpdateStaminaLabel();
        UpdateExperienceHud();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_isDead)
        {
            Velocity = Vector2.Zero;
            return;
        }

        float deltaTime = (float)delta;
        Vector2 inputDirection = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        bool wantsToSprint = Input.IsKeyPressed(Key.Shift) && inputDirection.LengthSquared() > 0.01f;
        bool isSprinting = wantsToSprint && _stamina > 0.0f;

        if (isSprinting)
        {
            _stamina = Mathf.Max(0.0f, _stamina - StaminaDrainPerSecond * deltaTime);
            _staminaRecoveryTimer = StaminaRecoveryDelay;
        }
        else
        {
            _staminaRecoveryTimer = Mathf.Max(0.0f, _staminaRecoveryTimer - deltaTime);
            if (_staminaRecoveryTimer <= 0.0f)
                _stamina = Mathf.Min(MaxStamina, _stamina + StaminaRecoveryPerSecond * deltaTime);
        }

        if (_isExhausted && _stamina >= MaxStamina * (SprintRecoveryThreshold / 100.0f))
            _isExhausted = false;

        float currentSpeed = _isExhausted
            ? MoveSpeed * ExhaustedSpeedMultiplier
            : isSprinting ? MoveSpeed * SprintSpeedMultiplier : MoveSpeed;
        Velocity = inputDirection * currentSpeed;
        if (_stamina <= 0.0f && isSprinting)
            _isExhausted = true;

        UpdateStaminaLabel();
        MoveAndSlide();
    }

    public override void _Process(double delta)
    {
        Vector2 directionToMouse = GetGlobalMousePosition() - GlobalPosition;
        if (directionToMouse.LengthSquared() > 0.001f)
            _aimPivot.GlobalRotation = directionToMouse.Angle();

        UpdateNearbyInteractable();
        if (_levelUpNoticeTimer > 0.0f)
        {
            _levelUpNoticeTimer = Mathf.Max(0.0f, _levelUpNoticeTimer - (float)delta);
            if (_levelUpNoticeTimer <= 0.0f)
                UpdateExperienceHud();
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (_isDead)
            return;

        if (@event is InputEventMouseButton mouseButton
            && mouseButton.Pressed
            && mouseButton.ButtonIndex == MouseButton.Left)
        {
            FirePistol();
            GetViewport().SetInputAsHandled();
            return;
        }

        if (@event is InputEventKey keyEvent
            && keyEvent.Pressed && !keyEvent.Echo && keyEvent.Keycode == Key.R)
        {
            ReloadPistol();
            GetViewport().SetInputAsHandled();
            return;
        }

        if (@event is InputEventKey interactEvent
            && interactEvent.Pressed && !interactEvent.Echo && interactEvent.Keycode == Key.E)
        {
            InteractWithNearbyObject();
            GetViewport().SetInputAsHandled();
        }
    }

    public void TakeDamage(float damage)
    {
        if (_isDead || damage <= 0.0f)
            return;

        _health = Mathf.Max(0.0f, _health - damage);
        _aimPivot.Modulate = new Color(1.0f, 0.48f, 0.42f, 1.0f);
        UpdateHealthLabel();

        SceneTreeTimer flashTimer = GetTree().CreateTimer(0.12);
        flashTimer.Timeout += () =>
        {
            if (IsInsideTree() && !_isDead)
                _aimPivot.Modulate = Colors.White;
        };

        if (_health <= 0.0f)
        {
            _isDead = true;
            Velocity = Vector2.Zero;
            _healthLabel.Text = "PLAYER DOWN";
        }
    }

    public void AddExperience(int amount)
    {
        if (_isDead || amount <= 0)
            return;

        _experience += amount;
        while (_experience >= _experienceToNextLevel)
        {
            _experience -= _experienceToNextLevel;
            _level++;
            _experienceToNextLevel = CalculateExperienceRequirement(_level);
            _levelUpNoticeTimer = 2.5f;
            _levelLabel.Text = $"LEVEL {_level}  -  LEVEL UP!";
            _levelLabel.AddThemeColorOverride("font_color", new Color(1.0f, 0.78f, 0.35f, 1.0f));
        }

        UpdateExperienceHud();
    }

    private static int CalculateExperienceRequirement(int level)
    {
        return Mathf.RoundToInt(100.0f * Mathf.Pow(1.18f, level - 1));
    }

    private void UpdateExperienceHud()
    {
        if (_levelUpNoticeTimer <= 0.0f)
        {
            _levelLabel.Text = $"LEVEL {_level:00}";
            _levelLabel.AddThemeColorOverride("font_color", new Color(0.35f, 0.92f, 0.82f, 1.0f));
        }

        _experienceLabel.Text = $"XP  {_experience:000} / {_experienceToNextLevel:000}";
    }

    public void AddReserveAmmo(int amount)
    {
        if (amount <= 0 || _isDead)
            return;

        _reserveAmmo += amount;
        UpdateAmmoLabel();
    }

    public void AddItem(string itemId, string displayName, int quantity)
    {
        if (_isDead || string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
            return;

        _inventoryItems.TryGetValue(itemId, out int currentQuantity);
        _inventoryItems[itemId] = currentQuantity + quantity;
        _itemLabel.Text = $"PICKED UP  {displayName}  x{quantity}  |  {GetTotalItemCount()} ITEMS";
    }

    public int GetItemCount(string itemId)
    {
        return _inventoryItems.TryGetValue(itemId, out int quantity) ? quantity : 0;
    }

    private int GetTotalItemCount()
    {
        int total = 0;
        foreach (int quantity in _inventoryItems.Values)
            total += quantity;
        return total;
    }

    private void UpdateItemLabel()
    {
        _itemLabel.Text = "ITEMS  0";
    }

    private void UpdateNearbyInteractable()
    {
        _nearbyInteractable = null;
        float nearestDistance = 88.0f;

        foreach (Node candidate in GetTree().GetNodesInGroup("interactables"))
        {
            if (candidate is not Node2D interactable || !GodotObject.IsInstanceValid(interactable))
                continue;

            float distance = GlobalPosition.DistanceTo(interactable.GlobalPosition);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                _nearbyInteractable = interactable;
            }
        }

        _interactionLabel.Visible = _nearbyInteractable != null;
        _interactionLabel.Text = _nearbyInteractable == null
            ? ""
            : _nearbyInteractable.HasMethod("GetPrompt")
                ? _nearbyInteractable.Call("GetPrompt").AsString()
                : "E  -  SEARCH SUPPLY CACHE";
    }

    private void InteractWithNearbyObject()
    {
        if (_nearbyInteractable == null || !GodotObject.IsInstanceValid(_nearbyInteractable))
            return;

        if (_nearbyInteractable.HasMethod("Interact"))
            _nearbyInteractable.Call("Interact", this);

        UpdateNearbyInteractable();
    }
    private void FirePistol()
    {
        if (_isReloading)
            return;

        ulong now = Time.GetTicksMsec();
        if (now < _nextShotTime)
            return;

        if (_ammoInMagazine <= 0)
        {
            UpdateAmmoLabel("EMPTY - PRESS R");
            return;
        }

        _nextShotTime = now + (ulong)(ShotInterval * 1000.0f);
        _ammoInMagazine--;
        _shotRay.ForceRaycastUpdate();

        Vector2 tracerEnd = _shotRay.TargetPosition;
        if (_shotRay.IsColliding())
        {
            Vector2 hitPosition = _shotRay.GetCollisionPoint();
            tracerEnd = _aimPivot.ToLocal(hitPosition);

            GodotObject collider = _shotRay.GetCollider();
            if (collider is Node hitNode && hitNode.HasMethod("TakeDamage"))
                hitNode.Call("TakeDamage", ShotDamage);
        }

        ShowShotTracer(tracerEnd);
        UpdateAmmoLabel();
    }

    private void ShowShotTracer(Vector2 endPoint)
    {
        _shotTracer.ClearPoints();
        _shotTracer.AddPoint(Vector2.Zero);
        _shotTracer.AddPoint(endPoint);
        _shotTracer.Visible = true;
        SceneTreeTimer timer = GetTree().CreateTimer(0.075);
        timer.Timeout += () => _shotTracer.Visible = false;
    }

    private async void ReloadPistol()
    {
        if (_isReloading || _ammoInMagazine >= MagazineSize || _reserveAmmo <= 0)
            return;

        _isReloading = true;
        UpdateAmmoLabel("RELOADING...");
        SceneTreeTimer timer = GetTree().CreateTimer(ReloadDuration);
        await ToSignal(timer, SceneTreeTimer.SignalName.Timeout);

        int needed = MagazineSize - _ammoInMagazine;
        int loaded = Math.Min(needed, _reserveAmmo);
        _ammoInMagazine += loaded;
        _reserveAmmo -= loaded;
        _isReloading = false;
        UpdateAmmoLabel();
    }

    private void UpdateStaminaLabel()
    {
        if (_isExhausted)
        {
            _staminaLabel.Text = $"EXHAUSTED   RECOVER TO {Mathf.CeilToInt(MaxStamina * (SprintRecoveryThreshold / 100.0f)):000}";
            _staminaLabel.AddThemeColorOverride("font_color", new Color(1.0f, 0.55f, 0.32f, 1.0f));
            return;
        }

        _staminaLabel.Text = $"STAMINA   {Mathf.CeilToInt(_stamina):000} / {Mathf.CeilToInt(MaxStamina):000}";
        _staminaLabel.AddThemeColorOverride("font_color", new Color(0.35f, 0.92f, 0.82f, 1.0f));
    }

    private void UpdateHealthLabel()
    {
        _healthLabel.Text = $"HEALTH   {Mathf.CeilToInt(_health):000} / {Mathf.CeilToInt(MaxHealth):000}";
    }

    private void UpdateAmmoLabel(string status = "")
    {
        _ammoLabel.Text = string.IsNullOrEmpty(status)
            ? $"PISTOL   {_ammoInMagazine:00} / {_reserveAmmo:00}"
            : status;
    }
}
