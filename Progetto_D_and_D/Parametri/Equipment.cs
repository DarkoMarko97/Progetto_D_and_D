using System;
using System.Collections.Generic;
using System.Text;

namespace Progetto_D_and_D.Parametri
{
    internal class Equipment
    {
        public List<string> EquipmentList { get; set; } = new List<string>();
        public List<string> ArmorProficiencies { get; set; } = new List<string>();
        public List<string> WeaponProficiencies { get; set; } = new List<string>();

        public List<Money> MoneyList = new List<Money>();

        public Equipment() { }
        public Equipment
            (
                List<string> ArmorProficiencies,
                List<string> WeaponProficiencies,
                List<string> EquipmentList,
                List<Money> MoneyList
            )
        {
            this.MoneyList = MoneyList;
            this.EquipmentList = EquipmentList;
            this.ArmorProficiencies = ArmorProficiencies;
            this.WeaponProficiencies = WeaponProficiencies;
        }
    }
}
