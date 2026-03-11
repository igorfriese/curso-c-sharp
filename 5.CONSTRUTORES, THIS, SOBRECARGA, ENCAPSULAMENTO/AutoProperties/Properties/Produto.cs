using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace AutoProperties
{
    internal class Produto
    {
        private string _nome; // ATRIBUTOS PRIVADOS
        public double Preco { get; private set; } // PROPRIEDADES AUTO IMPLEMENTADAS
        public int Quantidade { get; private set; }

        public Produto() // CONSTRUTORES
        {  
        }
        public Produto(string nome, double preco, int quantidade)
        {
            _nome = nome;
            Preco = preco;
            Quantidade = quantidade;
        }

        public string Nome // PROPRIEDADES CUSTOMIZADAS
        {
            get { return _nome; }
            set
            {
                if (value != null && value.Length > 1)
                {
                    _nome = value;
                }
            }
        }

        public double ValorTotalEmEstoque() // OUTROS MÉTODOS DA CLASSE
        {
            return Preco * Quantidade;
        }
        public void AdicionarProdutos(int quantidade)
        {
            Quantidade += quantidade;
        }
        public void RemoverProdutos(int quantidade)
        {
            Quantidade -= quantidade;
        }
        public override string ToString()
        {
            return _nome
            + ", $ "
            + Preco.ToString("F2", CultureInfo.InvariantCulture)
            + ", "
            + Quantidade
            + " unidades, Total: $ "
            + ValorTotalEmEstoque().ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}
