using ReducingBySteps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace Kata
{
    public class Operarray
    {
        
        public static long gcdi(long x, long y)
        {
            if (y == 0)
            {
                return Math.Abs(x); 
            }
            else
            {
                return Math.Abs(gcdi(y, x % y));
            }
        }
        public static long lcmu(long a, long b)
        {
            long res = a * b / gcdi(a, b);
            res = Math.Abs(res); 
            return res;
        }
        public static long som(long a, long b)
        {
            return a + b;
        }
        public static long maxi(long a, long b)
        {
            return Math.Max(a,b);
        }
        public static long mini(long a, long b)
        {
            return Math.Min(a, b);
        }
        public static long oper(Func<long, long, long> fct, long a, long b)
        {
            long res = fct(a, b);
            Console.WriteLine($"res = {res}"); 
            return res;
        }
        public static long[] OperArray(Func<long, long, long> fct, long[] arr, long init)
        {
            Console.WriteLine($"INPUT = {string.Join(", ", arr)} init = {init}");
            long[] res = new long[arr.Length];
            long val = init;
            for(int i = 0; i < arr.Length; i++)
            {
                val = fct(arr[i], val);
                res[i] = val; 
            }
            Console.WriteLine($"RESULT = {string.Join(", ", res)}");
            return res;
        }
    }
        public partial class Program
    {

        static void Main(string[] args)
        {
            
            Operarray.oper(Operarray.som, 1, 4);

            long[] a = new long[] { 18, 69, -90, -78, 65, 40 };
            Operarray.OperArray(Operarray.gcdi, a, a[0]);
            Operarray.OperArray(Operarray.lcmu, a, a[0]);
            Operarray.OperArray(Operarray.som, a, 0);
            Operarray.OperArray(Operarray.mini, a, a[0]);
            Operarray.OperArray(Operarray.maxi, a, a[0]);


            a = new long[] { 10, 70, -97, -84, -96, -16};
            Operarray.OperArray(Operarray.gcdi, a, 10);


        }
    }
}
