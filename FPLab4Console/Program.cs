using System;
using System.IO;

namespace C_SharpLab4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter first number: ");
            int inputFirstNumber = int.Parse(Console.ReadLine());
            Console.Write("Enter second number: ");
            int inputSecondNumber = int.Parse(Console.ReadLine());

            // Task 1 Greatest
            int greater = Utils.Greater(inputFirstNumber, inputSecondNumber);
            Console.WriteLine($"The greatest value is {greater}");

            // Task 2 Swap
            Console.WriteLine($"Before swap first number = {inputFirstNumber}, second number = {inputSecondNumber}");
            Utils.Swap(ref inputFirstNumber, ref inputSecondNumber);
            Console.WriteLine($"After swap first number = {inputFirstNumber}, second number = {inputSecondNumber}");

            // Task 3 Factorial
            int f; // Factorial result
            bool ok; // Factorial success or failure

            /// Get input for factorial
            Console.Write("Number for factorial: ");
            int x = int.Parse(Console.ReadLine());

            /// Test the factorial function 
            ok = Utils.Factorial(x, out f);
            /// Output factorial results 
            if (ok)
                Console.WriteLine("Factorial(" + x + ") = " + f);
            else
                Console.WriteLine("Cannot compute this factorial");

            // Task 4 FileDetails 
            Console.Write("Enter file path:");
            string fileName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(fileName))
            {
                Console.WriteLine("Path not found.");
                Console.ReadKey();
                return;
            }

            if (!File.Exists(fileName))
            {
                Console.WriteLine("Path not found.");
                Console.ReadKey();
                return;
            }

            try
            {
                string content = File.ReadAllText(fileName);

                Console.WriteLine("\nFile contein:");
                Console.WriteLine("----------------------------------------------------------------------");
                Console.WriteLine(content);
                Console.WriteLine("----------------------------------------------------------------------");

                FileInfo info = new FileInfo(fileName);
                Console.WriteLine($"\nFile size: {info.Length} byte");
                Console.WriteLine($"Created at: {info.CreationTime}");
                Console.WriteLine($"Last edit: {info.LastWriteTime}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in reding file:");
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
        }
    }
}
