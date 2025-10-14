using System;
using System.Collections.Generic;
using MarketSim.Models;

namespace MarketSim.Services
{
    public class MarketSimulation
    {
        private List<Product> simProducts = new List<Product>();
        private int totalFoodSold = 0;
        private int totalElectronicsSold = 0;
        private double totalRevenue = 0; // satış gelirleri
        private double totalCost = 0;    // stok yenileme maliyetleri
        private Random random = new Random();

        private int simulationDays = 30;
        private int maxDailySale = 20;
        private int dailyStock = 50;

        public void Start()
        {
            Console.WriteLine("Simulation started...\n");

            initProducts();

            for (int day = 1; day <= simulationDays; day++)
            {
                Console.WriteLine($"--- Day {day} ---");

                int dayFoodSold = 0;
                int dayElectronicsSold = 0;
                double dayRevenue = 0;
                double dayCost = 0;

                foreach (var product in simProducts)
                {
                    int maxPossibleSale = Math.Min(maxDailySale, product.getStock());
                    int sold = random.Next(0, maxPossibleSale + 1); 

                    if (sold > 0)
                    {
                        product.setStock(product.getStock() - sold);
                        double saleIncome = sold * product.getPrice();
                        dayRevenue += saleIncome;
                        totalRevenue += saleIncome;

                        if (product is Food)
                            dayFoodSold += sold;
                        else if (product is Electronics)
                            dayElectronicsSold += sold;

                        Console.WriteLine($"{product.getName()} sold {sold}, stock left {product.getStock()}");
                    }
                    else
                    {
                        Console.WriteLine($"{product.getName()} sold 0, stock left {product.getStock()}");
                    }
                }

                foreach (var product in simProducts)
                {
                    int toAdd = dailyStock - product.getStock();
                    if (toAdd > 0)
                    {
                        double costPerUnit = product.getCostPrice();
                        double restockCost = toAdd * costPerUnit;
                        dayCost += restockCost;
                        totalCost += restockCost;

                        product.setStock(dailyStock);
                        Console.WriteLine($"{product.getName()} restocked by {toAdd} units (cost: {restockCost:F2}), new stock: {product.getStock()}");
                    }
                    else
                    {
                        Console.WriteLine($"{product.getName()} no restock needed.");
                    }
                }

                // Günlük özet
                totalFoodSold += dayFoodSold;
                totalElectronicsSold += dayElectronicsSold;

                Console.WriteLine($"Day {day} summary: Revenue = {dayRevenue:F2}, Cost = {dayCost:F2}, Net = {(dayRevenue - dayCost):F2}\n");

                System.Threading.Thread.Sleep(200);
            }

            // Ay sonu rapor
            double netProfit = totalRevenue - totalCost;
            Console.WriteLine("=== End of Month Report ===");
            Console.WriteLine($"Total food products sold: {totalFoodSold}");
            Console.WriteLine($"Total electronics products sold: {totalElectronicsSold}");
            Console.WriteLine($"Total revenue (sales): {totalRevenue:F2}");
            Console.WriteLine($"Total cost (restocks): {totalCost:F2}");
            Console.WriteLine($"Net profit: {netProfit:F2}");
            Console.WriteLine("===========================\n");
        }

        private void initProducts()
        {
       
            for (int i = 1; i <= 5; i++)
            {
                var food = new Food(i, $"FoodProduct{i}", 10 + i * 5, dailyStock, DateTime.Now.AddDays(30));
                double foodCost = Math.Round(food.getPrice() * 0.6, 2);
                food.setCostPrice(foodCost);
                simProducts.Add(food);

                var elec = new Electronics(i + 5, $"ElectronicProduct{i}", 50 + i * 20, dailyStock, $"Brand{i}", 12);
                double elecCost = Math.Round(elec.getPrice() * 0.7, 2);
                elec.setCostPrice(elecCost);
                simProducts.Add(elec);
            }
        }
    }
}
