using System;

namespace CP1.Domain.Entities
{
    public class Produto
    {
        public Guid Id { get; private set; }
        public string Nome { get; private set; }
        public decimal PrecoUnitario { get; private set; }
        public int Quantidade { get; private set; }
        public decimal DescontoPercentual { get; private set; }

        public Produto(string nome, decimal precoUnitario, int quantidade, decimal descontoPercentual)
        {
            Id = Guid.NewGuid();
            Nome = nome;
            PrecoUnitario = precoUnitario;
            Quantidade = quantidade;
            DescontoPercentual = descontoPercentual;
        }

        public decimal CalcularCustoTotal()
        {
            return PrecoUnitario * Quantidade;
        }

        public decimal CalcularCustoFinal()
        {
            decimal custoTotal = CalcularCustoTotal();

            if (custoTotal > 5000)
            {
                decimal desconto = custoTotal * (DescontoPercentual / 100);
                return custoTotal - desconto;
            }

            return custoTotal;
        }

        public void ExibirDados()
        {
            Console.WriteLine($"\nProduto: {Nome}");
            Console.WriteLine($"Custo Total: R$ {CalcularCustoTotal():F2}");
            Console.WriteLine($"Desconto: {DescontoPercentual}");
            Console.WriteLine($"Custo Final: R$ {CalcularCustoFinal():F2}");
        }
    }
}