using System;
using System.Collections.Generic;
using System.Linq;
namespace Bai1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201 - 225LTC#02");
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
            var evenNumbers = numbers.Where(n => n % 2 == 0);

            Console.WriteLine("Cac so chan la:");
            foreach (var num in evenNumbers)
            {
                Console.Write(num + " "); 
            }
        }
    }
}
