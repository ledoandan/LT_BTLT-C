using System;
using System.Collections.Generic;

namespace bai16
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Le Doan Dan - 2415053122305");
            Dictionary<char, int> dict = new Dictionary<char, int>();

            Console.Write("Nhap chuoi: ");
            string chuoi = Console.ReadLine();

            foreach (char c in chuoi)
            {
                if (dict.ContainsKey(c))
                {
                    dict[c]++;  
                }
                else
                {
                    dict[c] = 1;    
                }
            }

            Console.WriteLine("Ket qua:");

            foreach (var item in dict)
            {
                Console.WriteLine(item.Key + " : " + item.Value);
            }

            Console.ReadKey();
        }
    }
}