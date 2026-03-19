using System;
using System.Collections.Generic;
using System.Linq;

namespace Bai7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201 - 225LTC#02");
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 11 };
            Console.WriteLine("Danh sach ban dau: " + string.Join(", ", numbers));
            bool hasGreaterThan10 = numbers.Any(n => n > 10);

            Console.WriteLine("Co so nao lon hon 10 khong?: " + hasGreaterThan10);
        }
    }
}