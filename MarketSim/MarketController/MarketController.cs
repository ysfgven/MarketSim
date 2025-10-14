using System;
using MarketSim.View;
using MarketSim.Input;
using MarketSim.Models;
using MarketSim.Services;
using System.Collections.Generic;

namespace MarketSim.Controller
{
    public class MarketController
    {
        private MarketService market;
        private Display display;

        public MarketController()
        {
            market = new MarketService();
            display = new Display();
        }

        public void Start()
        {
            bool running = true;
            while (running)
            {
                display.showMessage("1: Add Food | 2: Add Electronics | 3: Remove | 4: List All | 5: Search | 6: Start Simulation | 0: Exit");
                string choice;
                do
                {
                    choice = Console.ReadLine();
                } while (string.IsNullOrEmpty(choice));

                switch (choice)
                {
                    case "1":
                        addFood(); 
                        break;
                    case "2":
                        addElectronics();
                        break;
                    case "3": 
                        removeProduct(); 
                        break;
                    case "4":
                        showAllProducts();
                        break;
                    case "5":
                        searchProduct();
                        break;
                    case "6": // Simulation
                        MarketSimulation simulation = new MarketSimulation();
                        simulation.Start();
                        break;
                    case "0":
                        market.saveProducts();
                        running = false;
                        break;
                }
            }
        }

        private void addFood()
        {
            string name = InputHandler.getString("Enter Food Name:");
            double price = InputHandler.getDouble("Enter Price:");
            int stock = InputHandler.getInt("Enter Stock:");
            DateTime exp = DateTime.Parse(InputHandler.getString("Enter Expiration Date (yyyy-MM-dd):"));

            Food food = new Food(generateId(), name, price, stock, exp);
            market.addProduct(food);
            display.showMessage("Food added!");
        }

        private void addElectronics()
        {
            string name = InputHandler.getString("Enter Electronics Name:");
            double price = InputHandler.getDouble("Enter Price:");
            int stock = InputHandler.getInt("Enter Stock:");
            string brand = InputHandler.getString("Enter Brand:");
            int warranty = InputHandler.getInt("Enter Warranty Months:");

            Electronics elec = new Electronics(generateId(), name, price, stock, brand, warranty);
            market.addProduct(elec);
            display.showMessage("Electronics added!");
        }

        private void removeProduct()
        {
            int id = InputHandler.getInt("Enter Product ID to remove:");
            if (market.removeProduct(id))
                display.showMessage("Product removed.");
            else
                display.showMessage("Product not found.");
        }

        private void showAllProducts()
        {
            List<Product> products = market.listAll();
            display.showAllProducts(products);
        }

        private void searchProduct()
        {
            int id = InputHandler.getInt("Enter Product ID to search:");
            Product p = market.findProduct(id);
            display.showProduct(p);
        }

        private int generateId()
        {
            return market.listAll().Count + 1;
        }
    }
}
