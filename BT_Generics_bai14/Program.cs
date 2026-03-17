using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai14
{
    class Student
    {
        public int Id;
        public string Name;
    }
    internal class Program
    {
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
            Console.Write("Nhap ID sinh vien can xoa: ");
            int id = int.Parse(Console.ReadLine());
            int ck = 0;
            for(int i = 0; i < list.Count; i++)
            {
                    if (list[i].Id == id) 
                {
                        list.RemoveAt(i);
                    Console.WriteLine("\nDa xoa thanh cong");
                    ck = 1;
                    break;
                }   
            }
            if (ck == 0)
                Console.WriteLine("\nKhong tim thay sinh vien!");
            int stt2 = 1;
            Console.WriteLine("\nDanh sach sinh vien sau khi xoa: ");
            foreach (Student s in list)
            {
                Console.WriteLine("Sinh vien thu {0}: id: {1}, name: {2}", stt2++, s.Id, s.Name);
            }
        }
    }
}
