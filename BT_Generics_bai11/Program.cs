using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace bai11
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
            

            Console.Write("Nhap so luong sinh vien:");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine("------------------");
            for (int i = 0; i < n; i++)
            {
                
                Student student = new Student();
                Console.WriteLine("Nhap thong tin sv thu {0}:", i + 1);
                Console.Write("Nhap ID:");
                student.Id = int.Parse(Console.ReadLine());
                Console.Write("Nhap ten sv:");
                student.Name = Console.ReadLine();
                list.Add(student);
                Console.WriteLine("------------------");
            }
            int stt = 1;
            foreach (Student s in list)
            {
                Console.WriteLine("Sinh vien thu {0}: id: {1}, name: {2}", stt++,s.Id, s.Name);
            }

        }
    }
}
