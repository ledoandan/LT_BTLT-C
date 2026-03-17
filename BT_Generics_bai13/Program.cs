using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai13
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
            foreach (Student s in list)
            {
                Console.WriteLine("Sinh vien thu {0}: id: {1}, name: {2}", stt++, s.Id, s.Name);
            }
            int dem = 0;
            foreach(Student s in list)
            {
                dem += 1;
            }
            Console.WriteLine("\nList co tong so {0} sinh vien !", dem);
            Console.ReadKey();
        }
    }
}
