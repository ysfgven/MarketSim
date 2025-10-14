using MarketSim.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MarketSim.Services
{
     public class MarketService
    {
        private const string FileName = "products.json";
        private List<Product> products = new List<Product>();


        public void addProduct(Product p)
        {
            products.Add(p);

        }
        public Product findProduct(int id)
        {
            foreach (var p in products)
            {
                if (p.getId() == id)
                    return p;
            }
            return null; // bulunamazsa 
        }

        public bool removeProduct(int id)
        {
            for (int i = 0; i < products.Count; i++)
            {
                if (products[i].getId() == id)
                {
                    products.RemoveAt(i);
                    return true; // silme başarılı
                }
            }
            return false; // bulunamadı
        }

        public List<Product> listAll()
        {
            return products;
        }


        public void saveProducts()
        {
            var options = new JsonSerializerOptions { WriteIndented = true, IncludeFields = true };
            string json = JsonSerializer.Serialize(products, options);
            File.WriteAllText(FileName, json);
        }

        public List<Product> loadProducts()
        {
            if (!File.Exists(FileName))
                return new List<Product>();

            string json = File.ReadAllText(FileName);
            var options = new JsonSerializerOptions { IncludeFields = true };
            try
            {
                return JsonSerializer.Deserialize<List<Product>>(json, options) ?? new List<Product>();
            }
            catch
            {
                return new List<Product>();
            }
        }
    }


}

