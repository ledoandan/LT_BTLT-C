using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Doan Dan - 2415053122305");
            

            List<int> list = new List<int>();
            list.Add(1);
            list.Add(29);
            list.Add(21);
            list.Add(36);
            list.Add(5);
            Console.WriteLine("Mang truoc khi dao:");
            foreach (int i in list)
            {
                Console.WriteLine(i);
            }
            list.Reverse();
            Console.WriteLine("Mang sau khi dao:");
            foreach (int i in list)
            {
                Console.WriteLine(i);
            }
            Console.ReadKey();
        }
    }
}
