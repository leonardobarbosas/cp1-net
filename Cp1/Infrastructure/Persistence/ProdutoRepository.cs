using Cp1.Domain.Interfaces;
using CP1.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cp1.Infrastructure.Persistence
{
    public class ProdutoRepository : IProdutoRepository
    {
        private List<Produto> allProdutos = new List<Produto>();
        public void Adicionar(Produto produto) => allProdutos.Add(produto);
        public IEnumerable<Produto> ListarTodos() => allProdutos;
    }
}
