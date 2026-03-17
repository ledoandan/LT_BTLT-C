using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>();
            Console.WriteLine("Nhap 'y' de tinh tong!");
            Console.WriteLine("Nhap so nguyen:");
            while (true)
            {
                string ck = Console.ReadLine();
                if (ck == "y")
                    break;
                int x = int.Parse(ck);
                list.Add(x);
            }

            int tong = 0;
            foreach (int i in list)
            {
                tong += i;
            }
            Console.WriteLine("Tong: {0}",tong );
            Console.ReadKey();
        }
    }
}
