using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project1
{
    public class BeautyPerPrice
    {
        // Specifies the beauty for a given price
        public int Beauty { get; set; }

        // Specifies the price of a point
        public decimal Price { get; set; }

        // Default constructor
        public BeautyPerPrice() { }

        // Constructor that creates a Beauty per Price object 
        public BeautyPerPrice(double price, int beauty)
        {
            Price = (decimal)price;
            Beauty = beauty;
        }
    }
}
