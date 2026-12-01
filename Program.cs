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
            decimal secondNumber = ReadNumber("Enter second number: ");

            Console.WriteLine($"First number: {firstNumber}");
            Console.WriteLine($"Your operator choice: {selectedOperator}");
            Console.WriteLine($"Second number: {secondNumber}");

            decimal? result = Count(firstNumber, secondNumber, selectedOperator);

            if (result.HasValue)
            {
                Console.WriteLine($"Result: {result}");
            } 
            else
            {
                Console.WriteLine("Operation failed.");
            }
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

        static decimal? Count(decimal a, decimal b, char selectedOperator)
        {
            switch (selectedOperator)
            {
                case '+':
                    return a + b;
                case '-':
                    return a - b;
                case '*':
                    return a * b;
                case '/':
                    if (b == 0)
                    {
                        return null;
                    }
                    return a / b;
                default:
                    return null;
            }
        }
    }
}
