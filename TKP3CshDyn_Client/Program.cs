namespace TKP3CshDyn_Client
{
    class Program
    {
        static void Main(string[] args)
        {
            Type objType = Type.GetTypeFromProgID("TKP3_AutoSvr.CoMyMath.1");
            dynamic objMyMath = Activator.CreateInstance(objType);
            int res = objMyMath.Add(20, 7);
            int res1 = objMyMath.Subtract(200, 123);
            int res2 = objMyMath.Multiply(20, 7);
            int res3 = objMyMath.Divide(100, 5);
            Console.WriteLine("Result 20 + 7 = " + res);
            Console.WriteLine("Result 200 - 123 = " + res1);
            Console.WriteLine("Result 20 * 7 = " + res2);
            Console.WriteLine("Result 100 / 5 = " + res3);
            Console.ReadLine();

            Type fnType = Type.GetTypeFromProgID("TKP3_AutoSvr.CoFn03.1");
            dynamic objFn = Activator.CreateInstance(fnType);
            Console.WriteLine("Fun31(2.5, 3.7) = " + objFn.Fun31(2.5, 3.7));
            Console.WriteLine("Fun32(4, 5, 6) = " + objFn.Fun32(4, 5, 6));
            Console.WriteLine("Fun33(7) = " + objFn.Fun33(7));

            Console.ReadLine();
        }
    }
}
