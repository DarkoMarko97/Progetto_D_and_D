using System;
using System.Collections.Generic;
using System.Text;

namespace Progetto_D_and_D.Parametri
{
    internal class Money
    {
        public int Copper { get; set; }
        public int Silver { get; set; }
        public int Electrum { get; set; }
        public int Gold { get; set; }
        public int Platinum { get; set; }

        public Money
            (
                int Copper,
                int Silver,
                int Electrum,
                int Gold,
                int Platinum
            )
        {
            this.Copper = Copper;
            this.Silver = Silver;
            this.Electrum = Electrum;
            this.Gold = Gold;
            this.Platinum = Platinum;
        }
    }
}
