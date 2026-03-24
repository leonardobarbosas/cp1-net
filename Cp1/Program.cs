using Cp1.Application.Services;
using Cp1.Domain.Interfaces;
using Cp1.Infrastructure.Persistence;
using System;

class Program
{
    static void Main(string[] args)
    {
        IProdutoRepository repository = new ProdutoRepository();
        ProdutoService service = new ProdutoService(repository);

        Console.WriteLine("=== Cadastro de Produtos ===");

        Console.WriteLine("\nDigite os dados do Produto 1:");

        Console.Write("Nome: ");
        string nome1 = Console.ReadLine();

        Console.Write("Preço Unitário: ");
        decimal preco1 = decimal.Parse(Console.ReadLine());

        Console.Write("Quantidade: ");
        int qtd1 = int.Parse(Console.ReadLine());

        Console.Write("Desconto (%): ");
        decimal desc1 = decimal.Parse(Console.ReadLine());

        service.CadastrarNovoProduto(nome1, preco1, qtd1, desc1);

        Console.WriteLine("\nDigite os dados do Produto 2:");

        Console.Write("Nome: ");
        string nome2 = Console.ReadLine();

        Console.Write("Preço Unitário: ");
        decimal preco2 = decimal.Parse(Console.ReadLine());

        Console.Write("Quantidade: ");
        int qtd2 = int.Parse(Console.ReadLine());

        Console.Write("Desconto (%): ");
        decimal desc2 = decimal.Parse(Console.ReadLine());

        service.CadastrarNovoProduto(nome2, preco2, qtd2, desc2);

        Console.WriteLine("\n=== Catálogo ===");
        service.ExibirCatalogo();

        var produtos = repository.ListarTodos();

        var lista = new System.Collections.Generic.List<CP1.Domain.Entities.Produto>(produtos);

        var p1 = lista[0];
        var p2 = lista[1];

        Console.WriteLine("\n=== Comparação ===");

        if (p1.CalcularCustoFinal() > p2.CalcularCustoFinal())
        {
            Console.WriteLine($"Produto com maior custo final: {p1.Nome}");
        }
        else if (p2.CalcularCustoFinal() > p1.CalcularCustoFinal())
        {
            Console.WriteLine($"Produto com maior custo final: {p2.Nome}");
        }
        else
        {
            Console.WriteLine("Os dois produtos possuem o mesmo custo final.");
        }

        Console.WriteLine("\n=== Detalhes ===");
        p1.ExibirDados();
        p2.ExibirDados();
    }
}