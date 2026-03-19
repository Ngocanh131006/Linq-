using System;
using System.Collections.Generic;
using System.Linq;

namespace Bai2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201 - 225LTC#02");
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

            var greaterThanFive = numbers.Where(n => n > 5);

            Console.WriteLine("Cac so lon hon 5 la:");
            foreach (var num in greaterThanFive)
            {
                Console.Write(num + " ");
            }
        }
    }
}