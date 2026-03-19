using System;
using System.Collections.Generic;
using System.Linq;

namespace Bai5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201 - 225LTC#02");
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

            var squares = numbers.Select(n => n * n);

            Console.WriteLine("Binh phuong cac so la:");
            foreach (var num in squares)
            {
                Console.Write(num + " ");
            }
        }
    }
}