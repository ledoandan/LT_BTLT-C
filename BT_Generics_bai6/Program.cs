using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> list = new List<string>();

            list.Add("Dan");
            list.Add("Hai");
            list.Add("Loc");
            list.Add("Tuan");
            list.Add("Trang");

            Console.WriteLine("Nhap ten can kiem tra:");
            string ten = Console.ReadLine();

            if (list.Contains(ten))
            {
                Console.WriteLine("Ten ton tai trong danh sach!");
            }
            else
            {
                Console.WriteLine("Ten khong ton tai trong danh sach!");
            }

            Console.ReadKey();
        }
    }
}
