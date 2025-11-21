using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace countpositivenegitivezero
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the size of array:");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];
            Console.WriteLine("Enter the element:");
            for(int i = 0; i < n; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());
            }
            int pos = 0;
            int neg = 0;
            int zero = 0;
            foreach(int num in arr)
            {
                if (num > 0) pos++;
                else if (num < 0) neg++;
                else zero++;
            }
            Console.WriteLine("Positive: " + pos);
            Console.WriteLine("Negative: " + neg);
            Console.WriteLine("Zero: " + zero);
        }
    }
}
