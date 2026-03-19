using System;
using System.Collections.Generic;
using System.Linq;

namespace Bai11
{
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Score { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201 - 225LTC#02");
            List<Student> students = new List<Student>()
            {
                new Student{Id=1, Name="An", Score=8},
                new Student{Id=2, Name="Binh", Score=6},
                new Student{Id=3, Name="Chi", Score=9},
                new Student{Id=4, Name="Dung", Score=7}
            };

            Console.WriteLine("Danh sach sinh vien ban dau");
            foreach (var s in students)
            {
                Console.WriteLine($"ID: {s.Id} | Name: {s.Name} | Score: {s.Score}");
            }
            var topStudent = students.OrderByDescending(s => s.Score).FirstOrDefault();

            Console.WriteLine("\nSinh vien co diem cao nhat");
            if (topStudent != null)
            {
                Console.WriteLine($"ID: {topStudent.Id} | Name: {topStudent.Name,-5} | Score: {topStudent.Score}");
            }
        }
    }
}