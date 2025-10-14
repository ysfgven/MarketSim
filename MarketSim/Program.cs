using MarketSim.Controller;
using System;

namespace MarketSim
{
    class Program
    {
        public static void Main(string[] args)
        {
            MarketController controller = new MarketController();
            controller.Start();  

        }
    }



}
