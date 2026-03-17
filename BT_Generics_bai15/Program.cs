using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Doan Dan - 2415053122305");

            Dictionary<string, string> dict = new Dictionary<string, string>();

            dict.Add("Hello", "Xin chao");
            dict.Add("Apple", "Tao");
            dict.Add("Attack", "Tan cong");

            Console.Write("Nhap tu tieng anh:");
            String eng = Console.ReadLine();

            if (dict.ContainsKey(eng))
            {
                Console.WriteLine("Nghia Tieng Viet la: {0}", dict[eng]);
            }
            else
                Console.WriteLine("Khong tim thay nghia Tieng Viet");
        }
    }
}
