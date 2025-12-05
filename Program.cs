using System;

namespace Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int choice = SelectOperation();

            double number1 = AskNumber("Enter the first number: ");
            double number2 = AskNumber("Enter the second number: ");

            double result = 0;

            switch (choice)
            {
                case 1:
                    result = Add(number1, number2);
                    break;
                case 2:
                    result = Subtract(number1, number2);
                    break;
                case 3:
                    result = Multiply(number1, number2);
                    break;
                case 4:
                    result = Divide(number1, number2);
                    break;
            }

            PrintResult(result);
        }

        /// <summary>
        /// Asks the user to select a calculator operation (1–4).
        /// Continues until valid input is given.
        /// </summary>
        /// <returns>Operation number as int.</returns>
        static int SelectOperation()
        {
            while (true)
            {
                Console.WriteLine("Choose an operation:");
                Console.WriteLine("1 = Addition");
                Console.WriteLine("2 = Subtraction");
                Console.WriteLine("3 = Multiplication");
                Console.WriteLine("4 = Division");
                Console.Write("Your choice: ");

                string input = Console.ReadLine();

                if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 4)
                    return choice;

                Console.WriteLine("Invalid choice! Please enter a number between 1 and 4.\n");
            }
        }

        /// <summary>
        /// Asks for a number and validates it.
        /// </summary>
        /// <param name="message">Prompt message</param>
        /// <returns>Valid double number</returns>
        static double AskNumber(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (double.TryParse(input, out double number))
                    return number;

                Console.WriteLine("Invalid number! Please enter a valid numeric value.");
            }
        }

        /// <summary>
        /// Adds two numbers.
        /// </summary>
        static double Add(double a, double b) => a + b;

        /// <summary>
        /// Subtracts second number from the first.
        /// </summary>
        static double Subtract(double a, double b) => a - b;

        /// <summary>
        /// Multiplies two numbers.
        /// </summary>
        static double Multiply(double a, double b) => a * b;

        /// <summary>
        /// Divides first number by second. Handles division by zero.
        /// </summary>
        static double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Error: Cannot divide by zero!");
                return 0;
            }

            return a / b;
        }

        /// <summary>
        /// Prints the final result to the console.
        /// </summary>
        /// <param name="result">Result to print</param>
        static void PrintResult(double result)
        {
            Console.WriteLine($"\nResult: {result}");
        }
    }
}
