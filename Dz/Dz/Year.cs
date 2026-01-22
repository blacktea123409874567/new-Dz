using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dz
{
    public class Year
    {
        private string[] monthNames = { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };
        public string this[int index]
        {
            get{
                if (index < 1 || index > 12) throw new ArgumentException("index erroe.");
                return monthNames[index - 1];
            }
        }
    }
}
