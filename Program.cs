using System;
using System.Globalization;

namespace Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            decimal firstNumber = ReadNumber("Enter first number: ");
            char selectedOperator = ReadOperator();

            Console.WriteLine($"First number: {firstNumber}");
            Console.WriteLine($"Your operator choice: {selectedOperator}");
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

        static char ReadOperator()
        {
            while (true)
            {
                Console.Write("Choose your operator (+, -, *, /): ");
                string? input = Console.ReadLine();

                if (!string.IsNullOrEmpty(input) && input.Length == 1 && "+-*/".Contains(input))
                {
                    return input[0];
                }

                Console.WriteLine("Operator not valid! Please provide input +, -, *, or /");
            }
        }
    }
}
