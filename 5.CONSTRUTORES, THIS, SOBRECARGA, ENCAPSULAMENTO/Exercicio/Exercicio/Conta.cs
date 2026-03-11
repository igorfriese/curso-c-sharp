using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Exercicio
{
    internal class Conta
    {
        private string _nome;
        public double Saldo { get; private set; }
        public int NumeroConta { get; private set; }

        public Conta(int conta, string nome)
        {  
            NumeroConta = conta;
            _nome = nome;
        }
        public Conta(int conta, string nome, double depositoInicial) : this(conta, nome)
        {
            Deposito(depositoInicial);
        }
        public string Nome
        {
            get { return _nome; }
            set
            {
                if (value != null)
                {
                    _nome = value;
                }
            }
        }
        public void Deposito(double quantia)
        {
            Saldo += quantia;
        }
        public void Saque(double quantia)
        {
            Saldo -= quantia + 5.0;
        }
        public override string ToString()
        {
            return "Conta: " 
                    + NumeroConta 
                    + ", Titular: " 
                    + _nome 
                    + ", Saldo: $ " 
                    + Saldo.ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}
