using System;
using System.Collections.Generic;
using System.Text;

namespace PalavraThis
{
    internal class Produto
    {
        public string Nome;
        public double Preco;
        public int Quantidade;

        public Produto()
        {
            Quantidade = 0;
        }

        public Produto(string Nome, double Preco) : this() 
        {
            Nome = Nome;
            Preco = Preco;
        }
        public Produto(string nome, double preco, int quantidade) : this(nome, preco)
        {
            Quantidade = quantidade;
        }
    }
}
