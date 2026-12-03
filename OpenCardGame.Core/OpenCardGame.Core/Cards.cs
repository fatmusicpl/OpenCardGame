namespace OpenCardGame.Core;

public sealed class CityCard : Card
{
    public override CardType CardType => CardType.City;
    public ResourceType? Resource { get; set; }
    public int? Production { get; set; }
    public int RequiredWorkers { get; set; }
    public int RequiredWarriors { get; set; }
    public Faction RequiredFaction { get; set; }
}

public sealed class BuildingCard : Card
{
    public override CardType CardType => CardType.Building;
    public int? ProductionPerWorker { get; set; }
    public Conversion? OilFromFuel { get; set; }
    public Conversion? SteelFromIron { get; set; }
}

public sealed class WeaponCard : Card
{
    public override CardType CardType => CardType.Weapon;
    public WeaponType WeaponType { get; set; }
    public int Range { get; set; }
    public DefenseType DefenseType { get; set; }
    public int AttackSoft { get; set; }
    public int AttackHard { get; set; }
    public int AttackAir { get; set; }
}

public sealed class WarriorCard : Card
{
    public override CardType CardType => CardType.Warrior;
    public string Clan { get; set; } = "";
}