using System;
using System.Globalization;

namespace Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            decimal FirstNumber = ReadNumber("Drop your first number here: ");
            Console.WriteLine($"Your first number is {FirstNumber}");
        }

        static decimal ReadNumber(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input =  Console.ReadLine();

                if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal result))
                {
                    return result;
                }
            }
        }
    }
}
