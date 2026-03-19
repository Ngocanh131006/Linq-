using System;
using System.Collections.Generic;
using System.Linq;

namespace Bai18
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
                new Student{Id=5, Name="Em", Score=4}
            };
            Console.WriteLine("Danh sach sinh vien ban dau");
            foreach (var s in students)
            {
                Console.WriteLine($"ID: {s.Id} | Name: {s.Name,-5} | Score: {s.Score}");
            }
            var groupedStudents = students.GroupBy(s =>
                s.Score >= 8 ? "Gioi" :
                (s.Score >= 6 ? "Kha" : "Trung binh")
            );
            Console.WriteLine("\n Ket qua phan nhom sinh vien ");
            foreach (var group in groupedStudents)
            {
                Console.WriteLine($"\n>> Xep loai: {group.Key} (So luong: {group.Count()})");               
                foreach (var s in group)
                {
                    Console.WriteLine($"   - ID: {s.Id} | Name: {s.Name,-5} | Score: {s.Score}");
                }
            }
        }
    }
}