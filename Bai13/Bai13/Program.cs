using System;
using System.Collections.Generic;
using System.Linq;

namespace Bai13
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

            Console.WriteLine("Danh sach sinh vien ban dau ");
            foreach (var s in students)
            {
                Console.WriteLine($"ID: {s.Id} | Name: {s.Name,-5} | Score: {s.Score}");
            }
            var firstStudent = students.FirstOrDefault(s => s.Score > 7);

            Console.WriteLine("\nSinh vien dau tien co diem > 7 ");
            if (firstStudent != null)
            {
                Console.WriteLine($"ID: {firstStudent.Id} | Name: {firstStudent.Name,-5} | Score: {firstStudent.Score}");
            }
            else
            {
                Console.WriteLine("Khong tim thay sinh vien nao co diem > 7.");
            }
        }
    }
}