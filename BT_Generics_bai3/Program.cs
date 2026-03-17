using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>();
            int max;
            Console.WriteLine("Le Doan Dan - 2415053122305");
            Console.WriteLine("Nhap 'Y de tim max'");
            Console.WriteLine("Nhap so nguyen:");
            while (true)
            {
                String ck = Console.ReadLine();
                if (ck == "y")
                    break;
                int x = int.Parse(ck);
                list.Add(x);
            }
            max = list[0];
            foreach (int i in list)
            {
                if (i > max)
                    max = i;
            }
            Console.WriteLine("So lon nhat : {0}", max);
            Console.ReadKey();
        }
    }
}
