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

            // Show the menu and validate the choice
            Console.WriteLine("Choose an operation:");
            Console.WriteLine("1. Add");
            Console.WriteLine("2. Subtract");
            Console.WriteLine("3. Multiply");
            Console.WriteLine("4. Divide");
            Console.WriteLine("5. Modulus (remainder)");
            Console.Write("Enter 1-5: ");
            string choice = Console.ReadLine();
            while (choice != "1" && choice != "2" && choice != "3" && choice != "4" && choice != "5")
            {
                Console.Write("Invalid choice. Please enter a number from 1 to 5: ");
                choice = Console.ReadLine();
            }

            // Read the two numbers
            Console.Write("Enter the first number: ");
            double num1;
            while (!double.TryParse(Console.ReadLine(), out num1))
            {
                Console.Write("That's not a valid number. Try again: ");
            }

            Console.Write("Enter the second number: ");
            double num2;
            while (!double.TryParse(Console.ReadLine(), out num2))
            {
                Console.Write("That's not a valid number. Try again: ");
            }

            // Declared before the if/else chain so they can be used afterwards
            double result = 0;
            string operation = "";
            bool canCalculate = true;

            if (choice == "1")
            {
                result = num1 + num2;
                operation = "+";
            }
            else if (choice == "2")
            {
                result = num1 - num2;
                operation = "-";
            }
            else if (choice == "3")
            {
                result = num1 * num2;
                operation = "*";
            }
            else if (choice == "4")
            {
                if (num2 == 0)
                {
                    Console.WriteLine("Error: you can't divide by zero.");
                    canCalculate = false;
                }
                else
                {
                    result = num1 / num2;
                    operation = "/";
                }
            }
            else if (choice == "5")
            {
                if (num2 == 0)
                {
                    Console.WriteLine("Error: you can't take the remainder when dividing by zero.");
                    canCalculate = false;
                }
                else
                {
                    result = num1 % num2;
                    operation = "%";
                }
            }

            if (canCalculate)
            {
                Console.WriteLine($"Result: {num1} {operation} {num2} = {result}");
            }

            Console.WriteLine("Thank you for using the calculator!");
            Console.ReadLine(); // Keep console open
        }
    }
}