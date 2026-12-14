using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mr.Edip_s_Guzel_Programmers_Project2
{
    public class Stove : product
    {
       public int numberofheaters { get; set; } 
       public bool oven { get; set; }

      public bool gas { get; set; }
        public Stove() : base()
        {
            numberofheaters = 0;
            oven = false;
            gas = false;
        }
        public Stove(string id, string brand, string model, double price, int numberofheaters, bool oven, bool gas) : base(id, brand, model, price)
        {
            this.numberofheaters = numberofheaters;
            this.oven = oven;
            this.gas = gas;
        }

        public override string Showinfo()
        {
           return base.Showinfo() + Environment.NewLine +
           "Number of Heaters: " + numberofheaters + Environment.NewLine +
           "Oven: " + oven + Environment.NewLine +
           "Gas: " + gas;
        }

    }
}
