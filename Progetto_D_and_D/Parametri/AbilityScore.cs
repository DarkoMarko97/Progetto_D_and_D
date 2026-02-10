using System;
using System.Collections.Generic;
using System.Text;

namespace Progetto_D_and_D.Parametri
{
    internal class AbilityScore
    {
        public int Strength { get; set; }
        public int Dexterity { get; set; }
        public int Constitution { get; set; }
        public int Intelligence { get; set; }
        public int Wisdom { get; set; }
        public int Charisma { get; set; }
        public int StrengthMod => CalcolaModificatore(Strength);
        public int DexterityMod => CalcolaModificatore(Dexterity);
        public int ConstitutionMod => CalcolaModificatore(Constitution);
        public int IntelligenceMod => CalcolaModificatore(Intelligence);
        public int WisdomMod => CalcolaModificatore(Wisdom);
        public int CharismaMod => CalcolaModificatore(Charisma);
        public int ArmorClass { get; set; }
        public int Initiative => DexterityMod;
        public double Speed { get; set; }
        public int HitPoints { get; set; }
        public int TempHitPoints { get; set; }
        public int InspirationPoints { get; set; }
        public string HitDice { get; set; }
        public int PassivePerception { get; set; }
        public int ProficiencyBonus { get; set; }

        public AbilityScore() { }
        public AbilityScore
            (
                int Strength,
                int Dexterity,
                int Constitution,
                int Intelligence,
                int Wisdom,
                int Charisma,
                int StrengthMod,
                int DexterityMod,
                int ConstitutionMod,
                int IntelligenceMod,
                int WisdomMod,
                int CharismaMod,
                int ArmorClass,
                int Initiative,
                double Speed,
                int HitPoints,
                int TempHitPoints,
                int InspirationPoints,
                string HitDice,
                int PassivePerception,
                int ProficiencyBonus
            )
        {
            this.Strength = Strength;
            this.Dexterity = Dexterity;
            this.Constitution = Constitution;
            this.Intelligence = Intelligence;
            this.Wisdom = Wisdom;
            this.Charisma = Charisma;
            //this.StrengthMod = StrengthMod;
            //this.DexterityMod = DexterityMod;
            //this.ConstitutionMod = ConstitutionMod;
            //this.IntelligenceMod = IntelligenceMod;
            //this.WisdomMod = WisdomMod;
            //this.CharismaMod = CharismaMod;
            this.ArmorClass = ArmorClass;
            //this.Initiative = Initiative;
            this.Speed = Speed;
            this.HitPoints = HitPoints;
            this.TempHitPoints = TempHitPoints;
            this.InspirationPoints = InspirationPoints;
            this.HitDice = HitDice;
            this.PassivePerception = PassivePerception;
            this.ProficiencyBonus = ProficiencyBonus;
        }

        private static int CalcolaModificatore(int score)
        {
            return (int)Math.Floor((score - 10) / 2.0);
        }
    }
}
