using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mr.Edip_s_Guzel_Programmers_Project2
{
    public class product
    {
        public string ID { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }

        public double price { get; set; }

        public product()
        {
            ID = string.Empty;
            Brand = string.Empty;
            Model = string.Empty;
            price = 0.0;

        }
        public product(string id, string brand, string model, double price)
        {
            ID = id;
            Brand = brand;
            Model = model;
            this.price = price;

        }

        public virtual string Showinfo()
        {
           return 
           "ID: " + ID + Environment.NewLine +
           "Brand: " + Brand + Environment.NewLine +
           "Model: " + Model + Environment.NewLine +
           "Price: " + price;
        }

    }
}
