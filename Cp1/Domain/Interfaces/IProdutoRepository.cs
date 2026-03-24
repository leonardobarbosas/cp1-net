using CP1.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cp1.Domain.Interfaces
{
    public interface IProdutoRepository
    {
        void Adicionar(Produto produto);
        IEnumerable<Produto> ListarTodos();
    }

}