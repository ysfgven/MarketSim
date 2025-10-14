using System;

namespace MarketSim.Input
{
    public static class InputHandler
    {
        public static string getString(string prompt)
        {
            string input = null;
            do
            {
                Console.WriteLine(prompt);
                input = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(input));

            return input;
        }

        public static int getInt(string prompt)
        {
            Console.WriteLine(prompt);
            int value;
            while (!int.TryParse(Console.ReadLine(), out value))
                Console.WriteLine("Invalid input, try again.");
            return value;
        }

        public static double getDouble(string prompt)
        {
            Console.WriteLine(prompt);
            double value;
            while (!double.TryParse(Console.ReadLine(), out value))
                Console.WriteLine("Invalid input, try again.");
            return value;
        }
    }
}
