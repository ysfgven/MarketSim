using MarketSim.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketSim.View
{
     class Display
    {
        public void showAllProducts(List<Product> products)
        {
            if (products.Count == 0)
            {
                Console.WriteLine("No products in the market.");
                return;
            }

            foreach (var p in products)
            {
                p.displayInfo(); 
                Console.WriteLine("----------------------");
            }
        }

        public void showProduct(Product product)
        {
            if (product == null)
                Console.WriteLine("Product not found.");
            else
                product.displayInfo();
        }
        public void showMessage(string message)
        {
            Console.WriteLine(message);
        }

    }
}
