using Progetto_D_and_D.Parametri;

Character personaggio1 = new Character
{
    CharName = "Olwen Rhongomyniad",
    PlayerName = "Darko",
    CharClass = "Warrior",
    Level = 1,
    Exp = 0,
    Race = "Half-Orc",
    Background = "Folks Hero",
    Alignment = "Chaotic Good",
    Ideals = "",
    PersonalityTraits = "",
    Bonds = "",
    Flaws = "",
    Features = new List<string> { },
    Traits = new List<string> { },
    Languages = new List<string> { },
    AbilityScores = new AbilityScore
    {
        Strength = 16,
        Dexterity = 14,
        Constitution = 14,
        Intelligence = 10,
        Wisdom = 12,
        Charisma = 10,
        ArmorClass = 16,
        Speed = 30,
        HitPoints = 12,
        TempHitPoints = 0,
        InspirationPoints = 0,
        HitDice = "1d10",
        ProficiencyBonus = 2,
    },
    Equipments = new Equipment
    {
        ArmorProficiencies = { "Light Armor", "Medium Armor", "Shields" },
        WeaponProficiencies = { "Simple Weapons", "Martial Weapons" },
        EquipmentList = { "Longsword", "Shield", "Explorer's Pack" },
        MoneyList = { new Money(0, 0, 0, 10, 0) }
    }
};
Console.WriteLine(personaggio1);