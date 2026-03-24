using Cp1.Domain.Interfaces;
using CP1.Domain.Entities;

namespace Cp1.Application.Services
{
    public class ProdutoService
    {
        private readonly IProdutoRepository _produtoRepository;

        public ProdutoService(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public void CadastrarNovoProduto(string nome, decimal precoUnitario, int quantidade, decimal descontoPercentual)
        {
            Produto novoProduto = new Produto(nome, precoUnitario, quantidade, descontoPercentual);
            _produtoRepository.Adicionar(novoProduto);
        }

        public void ExibirCatalogo()
        {
            var TodosProdutosCadastrados = _produtoRepository.ListarTodos();
            foreach (var produto in TodosProdutosCadastrados)
            {
                Console.WriteLine($"Nome: {produto.Nome}, Quantidade: {produto.Quantidade}, Preço: {produto.PrecoUnitario}");
            }
        }
    }
}
