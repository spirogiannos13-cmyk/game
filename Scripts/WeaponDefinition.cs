using Godot;

public enum WeaponRarity { Common, Uncommon, Rare, Epic, Legendary }
public enum WeaponArchetype { Pistol, SubmachineGun, Shotgun, Rifle }
public enum WeaponModelShape { ServicePistol, ViperSmg, BreacherShotgun, IronRatSmg }

[GlobalClass]
public partial class WeaponDefinition : Resource
{
    [Export] public string WeaponId { get; set; } = "weapon_unknown";
    [Export] public string DisplayName { get; set; } = "Unknown Weapon";
    [Export] public string ModelName { get; set; } = "Unassigned Model";
    [Export] public WeaponArchetype Archetype { get; set; } = WeaponArchetype.Pistol;
    [Export] public WeaponRarity Rarity { get; set; } = WeaponRarity.Common;
    [Export(PropertyHint.MultilineText)] public string Description { get; set; } = "";
    [ExportGroup("Combat Stats")]
    [Export] public float Damage { get; set; } = 25.0f;
    [Export] public float FireInterval { get; set; } = 0.28f;
    [Export] public int MagazineSize { get; set; } = 12;
    [Export] public float ReloadDuration { get; set; } = 1.25f;
    [Export] public int StartingReserveAmmo { get; set; } = 48;
    [Export] public float SpreadDegrees { get; set; } = 0.0f;
    [Export] public float StaggerPower { get; set; } = 1.0f;
    [Export] public float CloseRangeDamageMultiplier { get; set; } = 1.0f;
    [ExportGroup("Model Identity")]
    [Export] public WeaponModelShape ModelShape { get; set; } = WeaponModelShape.ServicePistol;
    [Export] public Color ModelColor { get; set; } = new(0.12f, 0.14f, 0.15f, 1.0f);
    [Export] public float ModelScale { get; set; } = 1.0f;

    public string GetRarityName() => Rarity switch
    {
        WeaponRarity.Common => "COMMON",
        WeaponRarity.Uncommon => "UNCOMMON",
        WeaponRarity.Rare => "RARE",
        WeaponRarity.Epic => "EPIC",
        WeaponRarity.Legendary => "LEGENDARY",
        _ => "UNKNOWN"
    };
}
