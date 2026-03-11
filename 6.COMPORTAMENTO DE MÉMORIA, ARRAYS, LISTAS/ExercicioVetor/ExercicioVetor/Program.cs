using System;
using System.Globalization;

namespace ExercicioVetor
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("How many rooms will be rented? (1-10) ");
            int n = int.Parse(Console.ReadLine());

            Room[] vect = new Room[10];

            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine();
                Console.WriteLine($"Rent #{i}:");

                Console.Write("Name: ");
                string name = Console.ReadLine();

                Console.Write("Email: ");
                string email = Console.ReadLine();

                Console.Write("Room: ");
                int roomNumber = int.Parse(Console.ReadLine());

                vect[roomNumber] = new Room(name, email);
            }

            for (int i = 0; i < 10; i++)
            {
                if (vect[i] != null)
                {
                    Console.WriteLine(i + ": " + vect[i]);
                }
            }
            
        }
    }
}