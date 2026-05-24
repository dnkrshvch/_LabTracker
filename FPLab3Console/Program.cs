using System;

namespace C_SharpLab3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            var DayAndMounth = new WhatDay();
            // можно сделать метод проверки вводимых данных, но мы ограничемся одним годом, в то время как в ручном методе
            Console.Write("Please enter the year: ");
            int year = int.Parse(Console.ReadLine());

            Console.Write("Please enter a day number: ");
            int dayOfYear = int.Parse(Console.ReadLine());

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Метод реализации логики календаря");
            Console.ResetColor();
            Console.WriteLine(DayAndMounth.GetDateManual(year, dayOfYear));


            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n\nМетод с импользованием DateTime");
            Console.ResetColor();
            Console.WriteLine(DayAndMounth.GetDateAuto(year, dayOfYear));
            Console.ReadKey();

        }
    }
}
