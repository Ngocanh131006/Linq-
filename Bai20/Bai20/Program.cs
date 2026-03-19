using System;
using System.Collections.Generic;
using System.Linq;

namespace Bai20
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
                new Student{Id=4, Name="Dung", Score=7},
                new Student{Id=5, Name="Anh", Score=9.5},
                new Student{Id=6, Name="Phuc", Score=5}
            };

            Console.WriteLine("Danh sach sinh vien ban dau");
            foreach (var s in students)
            {
                Console.WriteLine($"ID: {s.Id} | Name: {s.Name,-5} | Score: {s.Score}");
            }

            var top3Students = students.OrderByDescending(s => s.Score).Take(3);

            Console.WriteLine("\nTop 3 sinh vien diem cao nhat");
            foreach (var s in top3Students)
            {
                Console.WriteLine($"ID: {s.Id} | Name: {s.Name,-5} | Score: {s.Score}");
            }
        }
    }
}