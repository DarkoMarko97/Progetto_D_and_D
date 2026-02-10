using System;
using System.Collections.Generic;
using System.Text;

namespace Progetto_D_and_D.Parametri
{
    internal class Character
    {
        public string CharName { get; set; }
        public string PlayerName { get; set; }
        public string CharClass { get; set; }
        public int Level { get; set; }
        public int Exp { get; set; }
        public string Race { get; set; }
        public string Background { get; set; }
        public string Alignment { get; set; }
        public string Ideals { get; set; }
        public string PersonalityTraits { get; set; }
        public string Bonds { get; set; }
        public string Flaws { get; set; }
        public List<string> Features { get; set; } = new List<string>();
        public List<string> Traits { get; set; } = new List<string>();
        public List<string> Languages { get; set; } = new List<string>();
        public AbilityScore AbilityScores { get; set; }
        public Equipment Equipments { get; set; }


        public Character() { }

        public Character
            (
                string CharName,
                string PlayerName,
                string CharClass,
                int Level,
                int Exp,
                string Race,
                string Background,
                string Alignment,
                string Ideals,
                string PersonalityTraits,
                string Bonds,
                string Flaws,
                List<string> Features,
                List<string> Traits,
                List<string> Languages,
                AbilityScore AbilityScores,
                Equipment Equipments


            )
        {
            this.CharName = CharName;
            this.PlayerName = PlayerName;
            this.CharClass = CharClass;
            this.Level = Level;
            this.Exp = Exp;
            this.Race = Race;
            this.Background = Background;
            this.Alignment = Alignment;
            this.Ideals = Ideals;
            this.PersonalityTraits = PersonalityTraits;
            this.Bonds = Bonds;
            this.Flaws = Flaws;
            this.Features = Features;
            this.Traits = Traits;
            this.Languages = Languages;
            this.AbilityScores = AbilityScores;
            this.Equipments = Equipments;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Name: {CharName} ({PlayerName})");
            sb.AppendLine($"Class: {CharClass}  Level: {Level}  Race: {Race}");
            sb.AppendLine($"Background: {Background}  Alignment: {Alignment}");
            if (AbilityScores != null)
            {
                sb.AppendLine($"STR {AbilityScores.Strength} ({AbilityScores.StrengthMod:+#;-#;0})  DEX {AbilityScores.Dexterity} ({AbilityScores.DexterityMod:+#;-#;0})  CON {AbilityScores.Constitution} ({AbilityScores.ConstitutionMod:+#;-#;0})");
                sb.AppendLine($"INT {AbilityScores.Intelligence} ({AbilityScores.IntelligenceMod:+#;-#;0})  WIS {AbilityScores.Wisdom} ({AbilityScores.WisdomMod:+#;-#;0})  CHA {AbilityScores.Charisma} ({AbilityScores.CharismaMod:+#;-#;0})");
                sb.AppendLine($"HP: {AbilityScores.HitPoints}  AC: {AbilityScores.ArmorClass}  Speed: {AbilityScores.Speed}");
            }
            if (Equipments != null)
            {
                sb.AppendLine($"Equipment: {string.Join(", ", Equipments.EquipmentList)}");
                sb.AppendLine($"Armor Prof: {string.Join(", ", Equipments.ArmorProficiencies)}");
                sb.AppendLine($"Weapon Prof: {string.Join(", ", Equipments.WeaponProficiencies)}");
                if (Equipments.MoneyList != null && Equipments.MoneyList.Count > 0)
                {
                    var m = Equipments.MoneyList[0];
                    sb.AppendLine($"Money: {m.Copper} cp, {m.Silver} sp, {m.Electrum} ep, {m.Gold} gp, {m.Platinum} pp");
                }
            }
            return sb.ToString();
        }
    }
}
