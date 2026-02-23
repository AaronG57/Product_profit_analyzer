using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _68859_t2
{
    internal class Product
    {
        public string ProductName;
        public int Quantity;
        public double Price;
        public int Profit;

        private string id;

        public Product(string ProductName,int Quantity,double Price,int Profit) 
        {
            this.ProductName = ProductName;
            this.Quantity = Quantity;
            this.Price = Price;
            this.Profit = Profit;
            this.id = GenerateId();
        }
        private string GenerateId()
        {
            Random rnd = new Random();
            int rand = rnd.Next(100000, 10000000);
            return $"{ProductName[0]}{ProductName[1]}_{rand}";
        }
        public string GetId()
        {
            return id;
        }
        public double sumofall()
        {
            double c = Quantity * Price;
            return c;
        }
        public double sumofallprofit() 
        {
            double d = (Quantity * Price * Profit)/100;
            return d;
        }

    }
}
