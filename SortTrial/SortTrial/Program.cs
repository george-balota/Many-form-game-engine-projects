using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortTrial
{
    class Program
    {
        static void Main(string[] args)
        {
            Stopwatch s = new Stopwatch();
            FileRead.ProcessFile("../../data.txt");
            int n = 10000;
            int[] v = new int[n];
            for (int i = 0; i < n; i++)
                v[i] = FileRead.GetNextAsValue();
            s.Start();
            Sorts.QuickSort(v, 0, n - 1);
            s.Stop();
            TimeSpan ts = s.Elapsed;
            Console.WriteLine($"Secs: {ts.TotalSeconds} - Milis: {ts.TotalMilliseconds}");
            Console.ReadLine();
        }
    }
}
