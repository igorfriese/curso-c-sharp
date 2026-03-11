using System;
using System.Globalization;

namespace Introducao
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1 

            //  int codigo1, np1, codigo2, np2;
            //  double valor1, valor2, total;
            //  
            //  string[] vet = Console.ReadLine().Split(' ');
            //  codigo1 = int.Parse(vet[0]);
            //  np1 = int.Parse(vet[1]);
            //  valor1 = double.Parse(vet[2], CultureInfo.InvariantCulture);
            //  
            //  string[] vet2 = Console.ReadLine().Split(' ');
            //  codigo2 = int.Parse(vet2[0]);
            //  np2 = int.Parse(vet2[1]);
            //  valor2 = double.Parse(vet2[2], CultureInfo.InvariantCulture);
            //  
            //  total = np1 * valor1 + np2 * valor2;
            //  
            //  Console.WriteLine("VALOR A PAGAR: R$ " + total.ToString("F2", CultureInfo.InvariantCulture));

            // 2

            //  double raio, area, pi;
            //  
            //  raio = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            //  
            //  pi = 3.14159;
            //  area = pi * Math.Pow(raio, 2);
            //  
            //  Console.WriteLine("A=" + area.ToString("F4", CultureInfo.InvariantCulture));

            //  int cod, quant;
            //  double total;
            //  
            //  string[] vet = Console.ReadLine().Split(' ');
            //  cod = int.Parse(vet[0]);
            //  quant = int.Parse(vet[1]);
            //  
            //  switch (cod)
            //  {
            //      case 1:
            //          total = quant * 4.00;
            //          Console.WriteLine("Total: R$ " + total.ToString("F2", CultureInfo.InvariantCulture));
            //          break;
            //      case 2:
            //          total = quant * 4.50;
            //          Console.WriteLine("Total: R$ " + total.ToString("F2", CultureInfo.InvariantCulture));
            //          break;
            //      case 3:
            //          total = quant * 5.00;
            //          Console.WriteLine("Total: R$ " + total.ToString("F2", CultureInfo.InvariantCulture));
            //          break;
            //      case 4:
            //          total = quant * 2.00;
            //          Console.WriteLine("Total: R$ " + total.ToString("F2", CultureInfo.InvariantCulture));
            //          break;
            //      case 5:
            //          total = quant * 1.50;
            //          Console.WriteLine("Total: R$ " + total.ToString("F2", CultureInfo.InvariantCulture));
            //          break;
            //      default:
            //          Console.WriteLine("Código inválido!");
            //          break;
            //  }

            //  3

            //  int senha;
            //  
            //  Console.WriteLine("DIGITE SUA SENHA:");
            //  senha = int.Parse(Console.ReadLine());
            //  
            //  while (senha != 2002)
            //  {
            //      Console.WriteLine("Senha Invalida");
            //      senha = int.Parse(Console.ReadLine());
            //  }
            //  Console.WriteLine("Acesso Permitido");

            //  4

            int N, dentro, fora;

            N = int.Parse(Console.ReadLine());

            int[] A;
            A = new int[N];

            for (int i = 0; i < N; i++)
            {

                A[i] = int.Parse(Console.ReadLine());
            }

            int contIn = 0;
            int contOut = 0;

            for (int i = 0; i < N; i++)
            {

                if (A[i] >= 10 && A[i] <= 20)
                {

                    contIn++;
                }
                else
                {

                    contOut++;
                }
            }

            Console.WriteLine(contIn + " in");
            Console.WriteLine(contOut + " out");
        }
    }
}