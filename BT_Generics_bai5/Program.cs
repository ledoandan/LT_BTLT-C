using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("le Doan Dan - 2415053122305");

            List<String> list = new List<String>();
            list.Add("Dan");
            list.Add("Hai");
            list.Add("Loc");
            list.Add("Tuan");
            list.Add("Trang");
            list.Add("Huyen");

            Console.WriteLine("Danh sach sv: ");
            foreach (String s in list) 
                Console.WriteLine(s);

            Console.WriteLine("-----------------------");
            Console.Write("Nhap ten sinh vien muon xoa:");
            String ten = Console.ReadLine();
            
            if (list.Contains(ten))
            {
                list.Remove(ten);
                Console.WriteLine("Da xoa thanh cong!");
            }
            else
            {
                Console.WriteLine("Khong tim thay sinh vien!");
            }
            Console.WriteLine("------------------------");
            Console.WriteLine("Danh sach sv sau khi xoa : ");
            foreach (String s in list)
                Console.WriteLine(s);
        }
    }
}
