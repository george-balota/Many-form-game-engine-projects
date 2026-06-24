using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RandomNumber
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] vec = new int[2];
            Randome r = new Randome();
            for (int i = 0; i < 1000000; i++)
            {
                vec[r.Rand() % vec.Length]++;
            }
            for (int i = 0; i < vec.Length; i++)
            {
                Console.WriteLine($"{i}: {vec[i]}");
            }
            Console.ReadLine();
        }
    }
}
