using System;

namespace MarketSim.Models
{
    public class Food : Product
    {

        private DateTime expirationDate;
        public Food(int id, string name, double price, int stock, DateTime expiration)
            : base(id, name, price, stock)
        {
            expirationDate = expiration;
        }

        public override void displayInfo()
        {
            base.displayInfo();
            Console.WriteLine($"Expiration Date: {expirationDate.ToShortDateString()}");
        }

        public DateTime getExpirationDate()
        {
            return expirationDate;
        }
        public void setExpirationDate(DateTime expirationDate)
        {
            this.expirationDate = expirationDate;
        }


    }
}
