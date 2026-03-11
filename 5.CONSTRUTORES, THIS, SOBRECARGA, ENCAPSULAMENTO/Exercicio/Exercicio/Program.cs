using Exercicio;
using System;
using System.Globalization;

namespace AutoProperties
{
    class Program
    {
        static void Main(string[] args)
        {
            Conta conta;

            Console.Write("Informe o número da conta: ");
            int numeroConta = int.Parse(Console.ReadLine());

            Console.Write("Informe o nome do titular da conta: ");
            string nome = Console.ReadLine();

            Console.WriteLine("Deseja fazer um depósito (s/n)");
            char fazerDeposito = char.Parse(Console.ReadLine());

            if (fazerDeposito == 's' || fazerDeposito == 'S')
            {
                Console.Write("Informe o valor do depósito inicial: ");
                double depositoInicial = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                conta = new Conta(numeroConta, nome, depositoInicial);
            }
            else
            {
                conta = new Conta(numeroConta, nome);
            }

            Console.WriteLine();
            Console.WriteLine("Dados da conta:");
            Console.WriteLine(conta);

            Console.WriteLine();
            Console.Write("Entre um valor para depósito: ");
            double quantia = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            conta.Deposito(quantia);
            Console.WriteLine("Dados da conta atualizados:");
            Console.WriteLine(conta);

            Console.WriteLine();
            Console.Write("Entre um valor para saque: ");
            quantia = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            conta.Saque(quantia);
            Console.WriteLine("Dados da conta atualizados:");
            Console.WriteLine(conta);
        }
    }
}