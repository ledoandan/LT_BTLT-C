using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>();

            Console.Write("Nhap so luong phan tu: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.Write("Nhap so thu {0}: ", i + 1);
                int x = int.Parse(Console.ReadLine());
                list.Add(x);
            }

            Dictionary<int, int> dict = new Dictionary<int, int>();

            foreach (int i in list)
            {
                if (dict.ContainsKey(i))
                    dict[i]++;
                else
                    dict[i] = 1;
            }

            int maxCount = 0;
            int soNhieuNhat = 0;

            foreach (var item in dict)
            {
                if (item.Value > maxCount)
                {
                    maxCount = item.Value;
                    soNhieuNhat = item.Key;
                }
            }

            Console.WriteLine("So xuat hien nhieu nhat: {0}", soNhieuNhat);
            Console.WriteLine("So lan xuat hien: {0}", maxCount);

            Console.ReadKey();   
        }
    }
}
