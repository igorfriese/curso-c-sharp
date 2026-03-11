using System;
using System.Globalization;
using System.Collections.Generic;
using System.Text;

namespace Exercicio3
{
    internal class Funcionario
    {
        public string Nome;
        public double SalarioBruto;
        public double Imposto;

        public double SalarioLiquido()
        {
            return SalarioBruto - Imposto;
        }

        public void AumentarSalario(double Porcentagem)
        {
            SalarioBruto += SalarioBruto * Porcentagem / 100.0;
        }

        public override string ToString()
        {
            return Nome 
            + ", $ " 
            + SalarioLiquido().ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}
