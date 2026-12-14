using System;
namespace PersonalCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            // Welcome message
            Console.WriteLine("Welcome to Your Personal Calculator!");
            Console.WriteLine("===================================");
            
            // Read the first number
            Console.Write("Enter the first number: ");
            double num1;
            while (!double.TryParse(Console.ReadLine(), out num1))
            {
                Console.Write("That's not a valid number. Try again: ");
            }

            // Read the operator
            Console.Write("Choose an operation (+, -, *, /): ");
            string op = Console.ReadLine();

            // Read the second number
            Console.Write("Enter the second number: ");
            double num2;
            while (!double.TryParse(Console.ReadLine(), out num2))
            {
                Console.Write("That's not a valid number. Try again: ");
            }

            // Calculate
            switch (op)
            {
                case "+":
                    Console.WriteLine($"Result: {num1} + {num2} = {num1 + num2}");
                    break;
                case "-":
                    Console.WriteLine($"Result: {num1} - {num2} = {num1 - num2}");
                    break;
                case "*":
                    Console.WriteLine($"Result: {num1} * {num2} = {num1 * num2}");
                    break;
                case "/":
                    if (num2 == 0)
                        Console.WriteLine("Error: you can't divide by zero.");
                    else
                        Console.WriteLine($"Result: {num1} / {num2} = {num1 / num2}");
                    break;
                default:
                    Console.WriteLine("Unknown operation. Please use +, -, * or /.");
                    break;
            }

            Console.WriteLine("Thank you for using the calculator!");
            Console.ReadLine(); // Keep console open
        }
    }
}