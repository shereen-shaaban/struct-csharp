using System;
using System.Collections.Generic;
using System.Text;

namespace Demoday4
{
    public struct Product
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public Product()
        {
            Name = "";//default for prevent nullable
            Quantity = 0;//default for prevent nullable
            Price = 1;
        }
        public Product(string _name,double _price ,int _quantity)
        {
			Name =_name ;
			Price =_price;
			Quantity =_quantity ;

        }
        public double Gettotalprice()
        {
            return Price*Quantity;
        }

    }
}
