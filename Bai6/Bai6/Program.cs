using System;
using System.Collections.Generic;
using System.Linq;

namespace Bai6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201 - 225LTC#02");
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

            int countEven = numbers.Count(n => n % 2 == 0);

            Console.WriteLine("So luong so chan la: " + countEven);
        }
    }
}