using System;

namespace Dz
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Product p = new Product {Name = "CoolItem", Price = 50.0m };
            
            try { p.Name = ""; } catch (Exception) {  }
            try { p.Price = -10m; } catch (Exception) {  };

            Year year = new Year();
            Console.WriteLine(year[1]);
            Console.WriteLine(year[13]); 
            try { Console.WriteLine(year); } catch (Exception) { }
        }
    }
}
