using Godot;

public partial class ZombieRunner : ZombieWalker
{
    public override void _Ready()
    {
        // Configure the Runner before the shared Walker lifecycle initializes its health.
        MaxHealth = 65.0f;
        MoveSpeed = 132.0f;
        DetectionRange = 720.0f;
        AttackRange = 30.0f;
        AttackDamage = 7.0f;
        AttackCooldown = 0.75f;
        ExperienceReward = 50;

        base._Ready();

        Polygon2D body = GetNode<Polygon2D>("Visuals/Body");
        Polygon2D clothing = GetNode<Polygon2D>("Visuals/Clothing");
        Polygon2D head = GetNode<Polygon2D>("Visuals/Head");
        Label healthLabel = GetNode<Label>("HealthLabel");

        body.Color = new Color(0.48f, 0.30f, 0.25f, 1.0f);
        clothing.Color = new Color(0.28f, 0.18f, 0.17f, 1.0f);
        head.Color = new Color(0.62f, 0.40f, 0.32f, 1.0f);
        healthLabel.Text = $"RUNNER  {Mathf.CeilToInt(MaxHealth):000}";
    }
}
