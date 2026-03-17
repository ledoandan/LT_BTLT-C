using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Doan Dan - 2415053122305");

            List<int> list = new List<int>();
            int n,x;
            Console.Write("Nhap so luong ptu: ");
            n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.Write("[{0}]: ", i+1);
                x = int.Parse(Console.ReadLine());
                list.Add(x);
            }
            
            list.Sort();

            Console.WriteLine("Day sau khi xap xep tang dan: ");
            for (int i = 0; i < n; i++)
            {
                Console.Write("[{0}]: ",i+1);
                Console.WriteLine(list[i]);
            }
               


        }
    }
}
