using System;
using System.Collections.Generic;
using System.Linq;

namespace Bai15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201 - 225LTC#02");
            List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };

            Console.WriteLine("Danh sach ban dau ");
            Console.WriteLine(string.Join(" ", numbers));
            var distinctNumbers = numbers.Distinct();
            Console.WriteLine("\nDanh sach sau khi loai bo phan tu trung");
            Console.WriteLine(string.Join(" ", distinctNumbers));
        }
    }
}