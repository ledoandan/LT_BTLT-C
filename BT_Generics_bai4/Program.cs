using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Doan Dan _ 2415053122305");


            List<int> list = new List<int>();
            Console.WriteLine("Nhap 'y' de dem so chan");
            Console.WriteLine("Nhap so nguyen: ");
            while (true) {
                String ck = Console.ReadLine();
                if (ck == "y")
                    break;
                int x = int.Parse(ck);
                list.Add(x);
            }
            int dem = 0;
            foreach (int i in list)
            {
                if (i % 2 == 0)
                    dem = dem + 1;
            }
            Console.WriteLine("Trong danh sach co {0} so chan!", dem);
        }
    }
}
