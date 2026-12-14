using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mr.Edip_s_Guzel_Programmers_Project2
{
    public class TV : product
    {
        public int size { get; set; }
        public int respondtime { get; set; }
        public bool smart { get; set; }

        public TV() : base()
        {
            size = 0;
            respondtime = 0;
            smart = false;
        }

        public TV(string id, string brand, string model, double price, int size, int responseTime, bool smart) : base(id, brand, model, price)
        {
            this.size = size;
                this.respondtime = responseTime;
                this.smart = smart;
            }

            public override string Showinfo()
        {
           return base.Showinfo() + Environment.NewLine +
           "Size: " + size + Environment.NewLine +
           "Response Time: " + respondtime + Environment.NewLine +
           "Smart: " + smart;
        }
    }
}
