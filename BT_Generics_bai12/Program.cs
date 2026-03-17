using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai12
{
    internal class Program
    {
        class Student
        {
            public int Id;
            public string Name;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Le Doan Dan - 2415053122305");

            List<Student> list = new List<Student>();
            list.Add(new Student { Id = 1, Name = "Dan" });
            list.Add(new Student { Id = 2, Name = "Hai" });
            list.Add(new Student { Id = 3, Name = "Trang" });

            int stt = 1;
            Console.WriteLine("Danh sach sinh vien: ");
            foreach (Student s in list)
            {
                Console.WriteLine("Sinh vien thu {0}: id: {1}, name: {2}", stt++, s.Id, s.Name);
            }
            Console.Write("Nhap ten sinh vien can tim:");
            String name = Console.ReadLine();
            Console.Write("\n");
            int ck=0;
            foreach (Student s in list)
            {
                if (s.Name == name)
                {
                    Console.WriteLine("id: {0}, name: {1}", s.Id, s.Name);
                    ck = 1;
                }
            }
            if (ck == 0)
                Console.WriteLine("Khong tim thay sinh vien ten {0}!", name);
            

        }
    }
}
