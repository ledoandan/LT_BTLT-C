using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Doan Dan - 2415053122305");

            List<int> list = new List<int>();
            int x;
            Console.Write("Nhap so phan tu:");
            int n = int.Parse(Console.ReadLine());
            for(int i=0; i < n; i++)
            {
                Console.Write("[{0}]: ",i+1);
                x = int.Parse(Console.ReadLine());
                list.Add(x);
            }

            int min = list[0];
            for (int i = 1; i < list.Count; i++) 
            {
                if (min > list[i])
                    min = list[i];
            }
            Console.WriteLine("Phan tu nho nhat tronh danh sach:{0}",min);


        }
    }
}
