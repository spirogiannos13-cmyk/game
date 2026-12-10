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
    [Export] public float MaxShield { get; set; } = 0.0f;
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
    private Polygon2D _weaponVisual = null!;
    private Label _weaponLabel = null!;
    private Label _ammoLabel = null!;
    private Label _healthLabel = null!;
    private Label _shieldLabel = null!;
    private Label _interactionLabel = null!;
    private Label _staminaLabel = null!;
    private Label _itemLabel = null!;
    private Label _levelLabel = null!;
    private Label _experienceLabel = null!;
    private readonly Dictionary<string, int> _inventoryItems = new();
    private Node2D _nearbyInteractable = null!;
    private float _health;
    private float _shield;
    private int _level = 1;
    private int _experience;
    private int _experienceToNextLevel = 100;
    private float _levelUpNoticeTimer;
    private int _pendingUpgradeSelections;
    private bool _isUpgradeSelectionActive;
    private Control _upgradeOverlay = null!;
    private Label _upgradeTitleLabel = null!;
    private VBoxContainer _upgradeOptionsContainer = null!;
    private readonly RandomNumberGenerator _upgradeRandom = new();
    private float _stamina;
    private float _staminaRecoveryTimer;
    private bool _isExhausted;
    private bool _isDead;

    public bool IsDead => _isDead;
    private bool _isReloading;
    private ulong _nextShotTime;
    private readonly List<WeaponDefinition> _weaponLoadout = new();
    private readonly Dictionary<string, Vector2I> _weaponAmmo = new();
    private WeaponDefinition _equippedWeapon = null!;
    private int _equippedWeaponIndex;

    public override void _Ready()
    {
        _aimPivot = GetNode<Node2D>("AimPivot");
        _shotRay = GetNode<RayCast2D>("AimPivot/ShotRay");
        _shotTracer = GetNode<Line2D>("AimPivot/ShotTracer");
        _weaponVisual = GetNode<Polygon2D>("AimPivot/Weapon");
        _ammoLabel = GetNode<Label>("CombatHud/AmmoLabel");
        _weaponLabel = GetNode<Label>("CombatHud/WeaponLabel");
        _healthLabel = GetNode<Label>("CombatHud/HealthLabel");
        _shieldLabel = GetNode<Label>("CombatHud/ShieldLabel");
        _interactionLabel = GetNode<Label>("CombatHud/InteractionLabel");
        _staminaLabel = GetNode<Label>("CombatHud/StaminaLabel");
        _itemLabel = GetNode<Label>("CombatHud/ItemLabel");
        _levelLabel = GetNode<Label>("CombatHud/LevelLabel");
        _experienceLabel = GetNode<Label>("CombatHud/ExperienceLabel");
        BuildUpgradeSelectionUi();
        _upgradeRandom.Randomize();
        UpdateItemLabel();
        InitializeWeaponLoadout();
        _health = MaxHealth;
        _shield = MaxShield;
        _stamina = MaxStamina;
        _shotRay.Enabled = true;
        _shotRay.AddException(this);
        UpdateAmmoLabel();
        UpdateWeaponLabel();
        UpdateHealthLabel();
        UpdateShieldLabel();
        UpdateStaminaLabel();
        UpdateExperienceHud();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_isDead || _isUpgradeSelectionActive)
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
        if (_equippedWeapon != null && _equippedWeapon.Archetype == WeaponArchetype.SubmachineGun && Input.IsMouseButtonPressed(MouseButton.Left))
            FireEquippedWeapon();
        if (_levelUpNoticeTimer > 0.0f)
        {
            _levelUpNoticeTimer = Mathf.Max(0.0f, _levelUpNoticeTimer - (float)delta);
            if (_levelUpNoticeTimer <= 0.0f)
                UpdateExperienceHud();
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (_isDead || _isUpgradeSelectionActive)
            return;

        if (@event is InputEventMouseButton mouseButton
            && mouseButton.Pressed
            && mouseButton.ButtonIndex == MouseButton.Left)
        {
            FireEquippedWeapon();
            GetViewport().SetInputAsHandled();
            return;
        }

        if (@event is InputEventKey keyEvent && keyEvent.Pressed && !keyEvent.Echo)
        {
            if (keyEvent.Keycode == Key.R)
            {
                ReloadEquippedWeapon();
                GetViewport().SetInputAsHandled();
                return;
            }
            int weaponIndex = keyEvent.Keycode switch { Key.Key1 => 0, Key.Key2 => 1, Key.Key3 => 2, Key.Key4 => 3, _ => -1 };
            if (weaponIndex >= 0)
            {
                EquipWeapon(weaponIndex);
                GetViewport().SetInputAsHandled();
                return;
            }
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

        float remainingDamage = damage;
        if (_shield > 0.0f)
        {
            float absorbedDamage = Mathf.Min(_shield, remainingDamage);
            _shield -= absorbedDamage;
            remainingDamage -= absorbedDamage;
            UpdateShieldLabel();
        }

        if (remainingDamage > 0.0f)
        {
            _health = Mathf.Max(0.0f, _health - remainingDamage);
            UpdateHealthLabel();
        }

        _aimPivot.Modulate = new Color(1.0f, 0.48f, 0.42f, 1.0f);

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
            _pendingUpgradeSelections++;
        }

        UpdateExperienceHud();
        if (_pendingUpgradeSelections > 0 && !_isUpgradeSelectionActive)
            ShowNextUpgradeSelection();
    }


    private sealed record UpgradeOption(string Id, string Title, string Description);

    private static readonly UpgradeOption[] AvailableUpgrades =
    {
        new("health", "FIELD MEDIC", "+20 maximum health and restore 20 health."),
        new("shield", "REINFORCED ARMOR", "+15 maximum shield and restore 15 shield."),
        new("stamina", "ENDURANCE TRAINING", "+25 maximum stamina and restore 25 stamina."),
        new("mobility", "LIGHT FOOTWORK", "+8% movement speed."),
        new("damage", "HARDENED AMMO", "+10% pistol damage."),
        new("magazine", "EXTENDED MAGAZINE", "+2 rounds to the pistol magazine."),
        new("reload", "QUICK HANDS", "Reload the pistol 15% faster.")
    };

    private void BuildUpgradeSelectionUi()
    {
        ColorRect dimmer = new()
        {
            Name = "UpgradeSelectionOverlay",
            Color = new Color(0.015f, 0.025f, 0.02f, 0.88f),
            MouseFilter = Control.MouseFilterEnum.Stop,
            Visible = false,
            ProcessMode = Node.ProcessModeEnum.Always
        };
        dimmer.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        GetNode<CanvasLayer>("CombatHud").AddChild(dimmer);
        _upgradeOverlay = dimmer;

        CenterContainer center = new()
        {
            ProcessMode = Node.ProcessModeEnum.Always
        };
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        dimmer.AddChild(center);

        PanelContainer panel = new()
        {
            CustomMinimumSize = new Vector2(720.0f, 430.0f),
            MouseFilter = Control.MouseFilterEnum.Stop
        };
        StyleBoxFlat panelStyle = new()
        {
            BgColor = new Color(0.055f, 0.075f, 0.065f, 1.0f),
            BorderColor = new Color(0.25f, 0.78f, 0.48f, 1.0f),
            BorderWidthLeft = 2,
            BorderWidthTop = 2,
            BorderWidthRight = 2,
            BorderWidthBottom = 2,
            CornerRadiusTopLeft = 12,
            CornerRadiusTopRight = 12,
            CornerRadiusBottomLeft = 12,
            CornerRadiusBottomRight = 12
        };
        panel.AddThemeStyleboxOverride("panel", panelStyle);
        center.AddChild(panel);

        VBoxContainer layout = new()
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
        };
        layout.AddThemeConstantOverride("separation", 16);
        panel.AddChild(layout);

        Label heading = new()
        {
            Text = "LEVEL UP",
            HorizontalAlignment = HorizontalAlignment.Center,
        };
        heading.AddThemeColorOverride("font_color", new Color(0.36f, 0.94f, 0.58f, 1.0f));
        heading.AddThemeFontSizeOverride("font_size", 34);
        layout.AddChild(heading);

        _upgradeTitleLabel = new Label
        {
            Text = "CHOOSE ONE UPGRADE",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        _upgradeTitleLabel.AddThemeColorOverride("font_color", new Color(0.9f, 0.9f, 0.82f, 1.0f));
        _upgradeTitleLabel.AddThemeFontSizeOverride("font_size", 18);
        layout.AddChild(_upgradeTitleLabel);

        _upgradeOptionsContainer = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        _upgradeOptionsContainer.AddThemeConstantOverride("separation", 12);
        layout.AddChild(_upgradeOptionsContainer);
    }

    private void ShowNextUpgradeSelection()
    {
        if (_upgradeOverlay == null || _upgradeOptionsContainer == null || _upgradeTitleLabel == null)
            return;

        _isUpgradeSelectionActive = true;
        GetTree().Paused = true;
        _upgradeOverlay.Visible = true;
        _upgradeTitleLabel.Text = $"LEVEL {_level:00}  -  CHOOSE ONE UPGRADE";

        foreach (Node child in _upgradeOptionsContainer.GetChildren())
        {
            _upgradeOptionsContainer.RemoveChild(child);
            child.QueueFree();
        }

        List<UpgradeOption> choices = new(AvailableUpgrades);
        for (int i = 0; i < 3 && choices.Count > 0; i++)
        {
            int choiceIndex = _upgradeRandom.RandiRange(0, choices.Count - 1);
            UpgradeOption option = choices[choiceIndex];
            choices.RemoveAt(choiceIndex);

            Button button = new()
            {
                Text = $"{option.Title}\n{option.Description}",
                CustomMinimumSize = new Vector2(0.0f, 82.0f),
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
                FocusMode = Control.FocusModeEnum.All
            };
            button.AddThemeFontSizeOverride("font_size", 18);
            button.AddThemeColorOverride("font_color", new Color(0.94f, 0.95f, 0.88f, 1.0f));
            StyleBoxFlat buttonStyle = new()
            {
                BgColor = new Color(0.10f, 0.16f, 0.12f, 1.0f),
                BorderColor = new Color(0.22f, 0.55f, 0.34f, 1.0f),
                BorderWidthLeft = 1,
                BorderWidthTop = 1,
                BorderWidthRight = 1,
                BorderWidthBottom = 1,
                CornerRadiusTopLeft = 8,
                CornerRadiusTopRight = 8,
                CornerRadiusBottomLeft = 8,
                CornerRadiusBottomRight = 8,
                ContentMarginLeft = 18.0f,
                ContentMarginRight = 18.0f,
                ContentMarginTop = 10.0f,
                ContentMarginBottom = 10.0f
            };
            button.AddThemeStyleboxOverride("normal", buttonStyle);
            button.Pressed += () => SelectUpgrade(option);
            _upgradeOptionsContainer.AddChild(button);
        }
    }

    private void SelectUpgrade(UpgradeOption option)
    {
        ApplyUpgrade(option.Id);
        _pendingUpgradeSelections = Mathf.Max(0, _pendingUpgradeSelections - 1);

        if (_pendingUpgradeSelections > 0)
        {
            ShowNextUpgradeSelection();
            return;
        }

        if (_upgradeOverlay != null)
            _upgradeOverlay.Visible = false;

        _isUpgradeSelectionActive = false;
        GetTree().Paused = false;
        UpdateHealthLabel();
        UpdateShieldLabel();
        UpdateStaminaLabel();
        UpdateAmmoLabel();
    }

    private void ApplyUpgrade(string upgradeId)
    {
        switch (upgradeId)
        {
            case "health":
                MaxHealth += 20.0f;
                _health = Mathf.Min(MaxHealth, _health + 20.0f);
                UpdateHealthLabel();
                break;
            case "stamina":
                MaxStamina += 25.0f;
                _stamina = Mathf.Min(MaxStamina, _stamina + 25.0f);
                UpdateStaminaLabel();
                break;
            case "shield":
                MaxShield += 15.0f;
                _shield = Mathf.Min(MaxShield, _shield + 15.0f);
                UpdateShieldLabel();
                break;
            case "mobility":
                MoveSpeed *= 1.08f;
                break;
            case "damage":
                if (_equippedWeapon != null)
                    _equippedWeapon.Damage *= 1.10f;
                break;
            case "magazine":
                if (_equippedWeapon != null)
                {
                    _equippedWeapon.MagazineSize += 2;
                    MagazineSize = _equippedWeapon.MagazineSize;
                    Vector2I ammo = _weaponAmmo[_equippedWeapon.WeaponId];
                    _weaponAmmo[_equippedWeapon.WeaponId] = new Vector2I(ammo.X + 2, ammo.Y);
                    UpdateAmmoLabel();
                }
                break;
            case "reload":
                if (_equippedWeapon != null)
                    _equippedWeapon.ReloadDuration = Mathf.Max(0.25f, _equippedWeapon.ReloadDuration * 0.85f);
                break;
        }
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

        if (_equippedWeapon == null)
            return;
        Vector2I ammo = _weaponAmmo[_equippedWeapon.WeaponId];
        _weaponAmmo[_equippedWeapon.WeaponId] = new Vector2I(ammo.X, ammo.Y + amount);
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
    private void InitializeWeaponLoadout()
    {
        string[] paths =
        {
            "res://Resources/Weapons/ServicePistol.tres",
            "res://Resources/Weapons/ViperSMG.tres",
            "res://Resources/Weapons/BreacherShotgun.tres",
            "res://Resources/Weapons/IronRatSMG.tres"
        };

        foreach (string path in paths)
        {
            WeaponDefinition definition = ResourceLoader.Load<WeaponDefinition>(path);
            if (definition == null)
            {
                GD.PushError($"Unable to load weapon definition: {path}");
                continue;
            }
            _weaponLoadout.Add(definition);
            _weaponAmmo[definition.WeaponId] = new Vector2I(definition.MagazineSize, definition.StartingReserveAmmo);
        }

        if (_weaponLoadout.Count > 0)
            EquipWeapon(0);
    }

    private void EquipWeapon(int index)
    {
        if (_isReloading || index < 0 || index >= _weaponLoadout.Count)
            return;

        _equippedWeaponIndex = index;
        _equippedWeapon = _weaponLoadout[index];
        MagazineSize = _equippedWeapon.MagazineSize;
        ShotDamage = _equippedWeapon.Damage;
        ShotInterval = _equippedWeapon.FireInterval;
        ReloadDuration = _equippedWeapon.ReloadDuration;

        Vector2[] silhouette = GetWeaponSilhouette(_equippedWeapon.ModelShape);
        if (silhouette.Length >= 3)
            _weaponVisual.Polygon = silhouette;
        _weaponVisual.Color = _equippedWeapon.ModelColor;
        _weaponVisual.Scale = Vector2.One * _equippedWeapon.ModelScale;
        _nextShotTime = 0;
        UpdateWeaponLabel();
        UpdateAmmoLabel();
    }

    private static Vector2[] GetWeaponSilhouette(WeaponModelShape shape)
    {
        return shape switch
        {
            WeaponModelShape.ViperSmg => new Vector2[]
            {
                new(-12, -3), new(-4, -3), new(-4, -6), new(8, -6), new(10, -3),
                new(29, -3), new(29, 0), new(21, 0), new(21, 3), new(12, 3),
                new(12, 6), new(7, 6), new(7, 3), new(-3, 3), new(-3, 7),
                new(-9, 7), new(-9, 3), new(-12, 3)
            },
            WeaponModelShape.BreacherShotgun => new Vector2[]
            {
                new(-17, -4), new(-5, -4), new(-5, -6), new(37, -6), new(39, -3),
                new(39, 3), new(36, 4), new(9, 4), new(9, 7), new(3, 7),
                new(3, 4), new(-12, 4), new(-12, 7), new(-17, 7)
            },
            WeaponModelShape.IronRatSmg => new Vector2[]
            {
                new(-15, -5), new(-5, -5), new(-5, -8), new(14, -8), new(17, -5),
                new(33, -5), new(35, -2), new(35, 3), new(30, 5), new(15, 5),
                new(12, 8), new(5, 8), new(2, 5), new(-8, 5), new(-8, 8), new(-15, 8)
            },
            _ => new Vector2[]
            {
                new(3, -2), new(8, -2), new(8, -4), new(23, -4), new(25, -2),
                new(25, 2), new(8, 2), new(7, 7), new(2, 7)
            }
        };
    }

    private void FireEquippedWeapon()
    {
        if (_isReloading || _equippedWeapon == null)
            return;

        ulong now = Time.GetTicksMsec();
        if (now < _nextShotTime)
            return;

        Vector2I ammo = _weaponAmmo[_equippedWeapon.WeaponId];
        if (ammo.X <= 0)
        {
            UpdateAmmoLabel("EMPTY - PRESS R");
            return;
        }

        _nextShotTime = now + (ulong)(_equippedWeapon.FireInterval * 1000.0f);
        _weaponAmmo[_equippedWeapon.WeaponId] = new Vector2I(ammo.X - 1, ammo.Y);
        _shotRay.ForceRaycastUpdate();

        Vector2 tracerEnd = _shotRay.TargetPosition;
        if (_shotRay.IsColliding())
        {
            Vector2 hitPosition = _shotRay.GetCollisionPoint();
            tracerEnd = _aimPivot.ToLocal(hitPosition);
            GodotObject collider = _shotRay.GetCollider();
            if (collider is Node hitNode && hitNode.HasMethod("TakeDamage"))
                hitNode.Call("TakeDamage", _equippedWeapon.Damage);
        }

        ShowShotTracer(tracerEnd);
        UpdateAmmoLabel();
    }

    private async void ReloadEquippedWeapon()
    {
        if (_isReloading || _equippedWeapon == null)
            return;

        Vector2I ammo = _weaponAmmo[_equippedWeapon.WeaponId];
        if (ammo.X >= _equippedWeapon.MagazineSize || ammo.Y <= 0)
            return;

        _isReloading = true;
        UpdateAmmoLabel("RELOADING...");
        SceneTreeTimer timer = GetTree().CreateTimer(_equippedWeapon.ReloadDuration);
        await ToSignal(timer, SceneTreeTimer.SignalName.Timeout);

        if (!IsInsideTree() || _equippedWeapon == null)
            return;
        ammo = _weaponAmmo[_equippedWeapon.WeaponId];
        int needed = _equippedWeapon.MagazineSize - ammo.X;
        int loaded = Math.Min(needed, ammo.Y);
        _weaponAmmo[_equippedWeapon.WeaponId] = new Vector2I(ammo.X + loaded, ammo.Y - loaded);
        _isReloading = false;
        UpdateAmmoLabel();
    }

    private void UpdateWeaponLabel()
    {
        if (_equippedWeapon == null)
        {
            _weaponLabel.Text = "NO WEAPON";
            return;
        }
        _weaponLabel.Text = $"{_equippedWeapon.DisplayName.ToUpperInvariant()}  |  {_equippedWeapon.GetRarityName()}  |  [{_equippedWeaponIndex + 1}]";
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

    private void UpdateShieldLabel()
    {
        _shieldLabel.Text = $"SHIELD   {Mathf.CeilToInt(_shield):000} / {Mathf.CeilToInt(MaxShield):000}";
        _shieldLabel.AddThemeColorOverride("font_color", _shield > 0.0f
            ? new Color(0.35f, 0.78f, 1.0f, 1.0f)
            : new Color(0.62f, 0.68f, 0.68f, 1.0f));
    }

    private void UpdateAmmoLabel(string status = "")
    {
        if (!string.IsNullOrEmpty(status))
        {
            _ammoLabel.Text = status;
            return;
        }
        if (_equippedWeapon == null)
        {
            _ammoLabel.Text = "NO AMMO";
            return;
        }
        Vector2I ammo = _weaponAmmo[_equippedWeapon.WeaponId];
        _ammoLabel.Text = $"AMMO   {ammo.X:00} / {ammo.Y:00}";
    }
}
