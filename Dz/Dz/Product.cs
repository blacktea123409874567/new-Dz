using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dz
{
    public class Product
    {
        private string name;
        private decimal price;
        public string Name
        {
            get { return name; }
            set
            {
                if (value == null || value == "") throw new ArgumentException("Name invalid.");
                name = value;
            }
        }
        public decimal Price
        {
            get { return price; }
            set
            {
                if (value < 0) throw new ArgumentException("Price invalid.");
                price = value;
            }
        }
    }
}
