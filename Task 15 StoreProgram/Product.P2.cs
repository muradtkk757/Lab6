using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProgram
{
    partial class Product
    {
    
        public double TotalValue()
        {
            return Price * Stock;
        }

        public void ApplyDiscount(double percent)
        {
            Price -= Price * percent / 100;
            OnPriceChanged();
        }
    }

}
