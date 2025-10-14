namespace MarketSim.Models
{
    public class Product
    {

        private int id;

        private string productName;
        private double price;
        private int stock;
        private double costPrice;

        public Product(int id, string name, double price, int stock)
        {
            this.id = id;
            productName = name;
            this.price = price;
            this.stock = stock;
        }
        public virtual void displayInfo()
        {
            Console.WriteLine($"ID: {id}, Name: {productName}, Price: {price}, Stock: {stock}");
        }

        public int getId()
        {
            return id;
        }

        public string getName()
        {
            return productName;
        }
        public double getPrice()
        {
            return price;
        }
        public int getStock()
        {
            return stock;
        }
        public void setStock(int newStock)
        {
            stock = newStock;
        }
        public double getCostPrice()
        {
            return costPrice;
        }

        public void setCostPrice(double newCostPrice)
        {
            costPrice = newCostPrice;
        }



    }
}
