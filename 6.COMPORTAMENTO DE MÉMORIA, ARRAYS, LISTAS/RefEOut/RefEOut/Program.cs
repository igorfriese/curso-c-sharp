using System;
using System.Globalization;

namespace RefEOut
{
    class Program
    {
        static void Main(string[] args)
        {   
            /* 
            MODIFICADOR REF

            int a = 10;
            Calculator.Triple(ref a);
            Console.WriteLine(a); 
            */

            // MODIFICADOR OUT
            int a = 10;
            int triple;
            Calculator.Triple(a, out triple);
            Console.WriteLine(triple);
        }
    }
}