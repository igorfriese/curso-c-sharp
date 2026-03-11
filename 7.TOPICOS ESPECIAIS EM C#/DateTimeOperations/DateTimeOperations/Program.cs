using System;
using System.Globalization;

namespace DateTimeProps
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
            DateTime d = new DateTime(2001, 8, 15, 13, 45, 58);

            DateTime d2 = d.AddHours(2);
            DateTime d3 = d.AddMinutes(3);

            Console.WriteLine(d);
            Console.WriteLine(d2);
            Console.WriteLine(d3);
            */

            DateTime d1 = new DateTime(2000, 10, 15);

            DateTime d2 = new DateTime(2000, 10, 18);

            TimeSpan t = d2.Subtract(d1);

            Console.WriteLine(t);
        }
    }
}