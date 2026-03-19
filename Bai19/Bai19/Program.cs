using System;
using System.Collections.Generic;
using System.Linq;

namespace Bai19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201 - 225LTC#02");
            List<int> numbers = new List<int> { 1, 2, 2, 3, 3, 4,4,4, 4, 4, 5 };

            Console.WriteLine("Danh sach ban dau");
            Console.WriteLine(string.Join(" ", numbers));
            var mostFrequentNumber = numbers.GroupBy(n => n)
                                            .OrderByDescending(g => g.Count())
                                            .Select(g => g.Key)
                                            .FirstOrDefault();

            Console.WriteLine("\nSo xuat hien nhieu nhat");
            Console.WriteLine("Ket qua: " + mostFrequentNumber);
        }
    }
}