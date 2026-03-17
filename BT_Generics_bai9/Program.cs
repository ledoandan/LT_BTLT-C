using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Doan Dan - 2415053122305");

            List<int> list = new List<int>();
            int x;
            Console.Write("Nhap so luong phan tu:");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.Write("[{0}]",i+1);
                x = int.Parse(Console.ReadLine());
                if(!list.Contains(x))
                    list.Add(x); 
            }
            Console.WriteLine("Danh sach khong chua phan tu trung:");
            
            foreach(int i in list)
            {
                Console.WriteLine(i); 
            }

        }
    }
}
