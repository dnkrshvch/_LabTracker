using TKP3AutoSvrLib;

class Program
{
    static void Main()
    {
        CoMyMath math = new CoMyMath();
        Console.WriteLine("20 + 7 = " + math.Add(20, 7));
        Console.WriteLine("200 - 123 = " + math.Subtract(200, 123));
        Console.WriteLine("20 * 7 = " + math.Multiply(20, 7));
        Console.WriteLine("100 / 5 = " + math.Divide(100, 5));

        CoFn03 fn = new CoFn03();
        Console.WriteLine("Fun31(2.5, 3.7) = " + fn.Fun31(2.5, 3.7));
        Console.WriteLine("Fun32(4, 5, 6) = " + fn.Fun32(4, 5, 6));
        Console.WriteLine("Fun33(7) = " + fn.Fun33(7));

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}