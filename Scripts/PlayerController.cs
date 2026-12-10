using System;
using Godot;

public partial class PlayerController : CharacterBody2D
{
    [Export] public float MoveSpeed { get; set; } = 220.0f;
    [Export] public int MagazineSize { get; set; } = 12;
    [Export] public float ShotDamage { get; set; } = 25.0f;
    [Export] public float ShotInterval { get; set; } = 0.28f;
    [Export] public float ReloadDuration { get; set; } = 1.25f;

    private Node2D _aimPivot = null!;
    private RayCast2D _shotRay = null!;
    private Line2D _shotTracer = null!;
    private Label _ammoLabel = null!;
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
        _ammoInMagazine = MagazineSize;
        _shotRay.Enabled = true;
        _shotRay.AddException(this);
        UpdateAmmoLabel();
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 inputDirection = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        Velocity = inputDirection * MoveSpeed;
        MoveAndSlide();
    }

    public override void _Process(double delta)
    {
        Vector2 directionToMouse = GetGlobalMousePosition() - GlobalPosition;
        if (directionToMouse.LengthSquared() > 0.001f)
            _aimPivot.GlobalRotation = directionToMouse.Angle();
    }

    public override void _Input(InputEvent @event)
    {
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
        }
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

    private void UpdateAmmoLabel(string status = "")
    {
        _ammoLabel.Text = string.IsNullOrEmpty(status)
            ? $"PISTOL   {_ammoInMagazine:00} / {_reserveAmmo:00}"
            : status;
    }
}
