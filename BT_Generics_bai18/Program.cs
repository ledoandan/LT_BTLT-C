using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai18
{
    public class Student
    {
        public string Name;
        public double Score;
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Doan Dan - 2415053122305");

            List<Student> list = new List<Student>();
            list.Add(new Student { Name = "Dan", Score = 7});
            list.Add(new Student { Name = "Hai", Score = 8});
            list.Add(new Student { Name = "Trang", Score =10});
            list.Add(new Student { Name = "Huyen", Score = 9});

            Student maxStudent = list[0];

            foreach (Student s in list)
            {
                if (s.Score > maxStudent.Score)
                {
                    maxStudent = s;
                }
            }
            Console.WriteLine("Sinh vien co diem cao nhat:\nTen: {0}, Diem: {1}", maxStudent.Name, maxStudent.Score);
            Console.ReadKey();
        }
    }
}
