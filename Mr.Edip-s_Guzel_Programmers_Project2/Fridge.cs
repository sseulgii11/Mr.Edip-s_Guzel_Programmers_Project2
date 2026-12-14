using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mr.Edip_s_Guzel_Programmers_Project2
{
    public class Fridge : product
    {
        public double capacity { get; set; }
        public string electricity { get; set; }
        public double noise { get; set; }

        public Fridge() : base()
        {
            capacity = 0.0;
            electricity = string.Empty;
            noise = 0.0;
        }

        public Fridge(string id, string brand, string model, double price, double capacity, string electricity, double noise) : base(id, brand, model, price)
        {
            this.capacity = capacity;
            this.electricity = electricity;
            this.noise = noise;
        }

        public override string Showinfo()
        {
           return base.Showinfo() + Environment.NewLine +
           "Capacity: " + capacity + Environment.NewLine +
           "Electricity: " + electricity + Environment.NewLine +
           "Noise: " + noise;
        }
       
    }
}
