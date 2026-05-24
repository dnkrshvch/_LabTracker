using System;

namespace C_SharpLab2
{
    internal class Lab2
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Exercise 1");
            Console.ResetColor();
            var accountEnum = new AccountTypeExample();
            accountEnum.OutputAccountTypeData();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n\nExercise 2");
            Console.ResetColor();
            var bankStruct = new BankAccountExample();
            bankStruct.AddDataAboutBankAccount();
            bankStruct.AccountMenu();
            Console.ReadLine();
        }
    }
}

