using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProgram
{
    public partial class Product
    {
        public bool ValidatePrice()
        {
            return Price > 0;
        }

        public bool ValidateQuantity()
        {
            return Stock > 0;
        }
        partial void OnPriceChanged()
        {
            Console.WriteLine("Price changed");
        }
    }
}