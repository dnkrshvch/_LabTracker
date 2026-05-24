using System;

namespace C_SharpLab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "C-SharpLab1";
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Choose task:");
                Console.WriteLine("1 - Greeting");
                Console.WriteLine("2 - Dividing");
                Console.WriteLine("0 - Exit");
                Console.WriteLine();

                Console.Write("Input task number: ");

                if (!int.TryParse(Console.ReadLine(), out int input))
                {
                    Console.WriteLine("Invalid input");
                    Pause();
                    continue;
                }

                switch (input)
                {
                    case 0:
                        return; // корректный выход

                    case 1:
                        Greating();
                        break;

                    case 2:
                        Dividing();
                        break;

                    default:
                        Console.WriteLine("Number of task does not exist!");
                        break;
                }

                Pause();
            }
        }
        public static void Greating()
        {
            string myName;

            Console.WriteLine("Please enter your name");
            myName = Console.ReadLine();
            Console.WriteLine("Hello {0}", myName);
        }

        public static void Dividing()
        {
            try
            {
                Console.WriteLine("Please enter the first integer"); string temp = Console.ReadLine();
                int i = Int32.Parse(temp);

                Console.WriteLine("Please enter the second integer"); temp = Console.ReadLine();
                int j = Int32.Parse(temp);

                int k = i / j;
                Console.WriteLine("The result of dividing {0} by {1} is {2}", i, j, k);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Cannot divide by zero! Please try again.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input! Enter a valid integer.");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Unexpected error: {e.Message}");
            }
        }
        static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Press Enter to return to menu...");
            Console.ReadLine();
        }
    }
}
