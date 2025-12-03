using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeShopApp
{
 
        public class CoffeeShop
        {
            public int CalculateTotal(int coffeeQty, int sandwichQty)
            {
                int coffeePrice = 5;
                int sandwichPrice = 7;

                return (coffeeQty * coffeePrice) + (sandwichQty * sandwichPrice);
            }
        }
    }


