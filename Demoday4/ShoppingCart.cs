using System;
using System.Collections.Generic;
using System.Text;

namespace Demoday4
{
    public struct ShoppingCart
    {
        private double[] prices;
        
        public ShoppingCart(int size)
        {
            prices= new double[size];
            
	    }
        public double this[int index]
        { 
            get=>prices[index];
            set
            {
                prices[index]= value;
            }
        }
        public double gettotal(){
            double total= 0;
            foreach (var item in prices)
            {
                total += item;
            }
            return total;
        }
        public void ApplyDiscount(double percent)//discount for every piece(index)from array
        {
            if (percent > 0 && percent < 100)
            {

                for (int i = 0; i < prices.Length; i++)
                {
                    prices[i] -= prices[i] * (percent / 100);

                }
                for (int i=0;i<prices.Length;i++)
                    Console.WriteLine($"price {i + 1} after discount = {prices[i]}");
                

            }

        }
		}
}
