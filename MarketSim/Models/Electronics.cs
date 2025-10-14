using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketSim.Models
{
    class Electronics : Product
    {
        private int warrantyPeriod;
        private string brand;

        public Electronics(int id, string name, double price, int stock, string brand, int warranty) : base(id, name, price, stock)
        {
            this.brand = brand;
            warrantyPeriod = warranty;
        }

        public int getWarrantyPeriod()
        {
            return warrantyPeriod;
        }

        public void setWarrantyPeriod(int value)
        {
            if (value < 0) throw new ArgumentException("Warranty must be >= 0");
            warrantyPeriod = value;
        }

        public string getBrand()
        {
            return brand;
        }

        public void setBrand(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) 
                throw new ArgumentException("Brand cannot be empty");
            brand = value;
        }
    }
}
