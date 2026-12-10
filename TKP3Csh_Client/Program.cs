using System.Runtime.InteropServices;
using TKP3AutoSvrLib;

namespace TKP3Csh_Client
{
    class Program
    {
        static void Main(string[] args)
        {
            var obj = new CoMyMath();
            IMyMath pimymath = obj;
            int res = pimymath.Add(20, 7);
            Console.WriteLine(res);
            res = pimymath.Subtract(200, 123);
            Console.WriteLine(res);
            res = pimymath.Multiply(20, 7);
            Console.WriteLine(res);
            res = pimymath.Divide(100, 5);
            Console.WriteLine(res);
            Console.ReadLine();

            var objFn = new CoFn03();
            IFn03 pfn = (IFn03)objFn;
            Console.WriteLine(pfn.Fun31(2.5, 3.7));
            Console.WriteLine(pfn.Fun32(4, 5, 6));
            Console.WriteLine(pfn.Fun33(7));
            Console.ReadLine();

            Marshal.ReleaseComObject(pimymath);
            Marshal.ReleaseComObject(pfn);
        }
    }
}
