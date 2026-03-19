using System;
using System.Collections.Generic;
using System.Linq;

namespace Bai3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201 - 225LTC#02");
            List<int> numbers = new List<int> { 8, 2, 5, 1, 7, 4, 6, 3 };
            var sortedAsc = numbers.OrderBy(n => n);

            Console.WriteLine("Danh sach sap xep tang dan:");
            foreach (var num in sortedAsc)
            {
                Console.Write(num + " ");
            }
        }
    }
}