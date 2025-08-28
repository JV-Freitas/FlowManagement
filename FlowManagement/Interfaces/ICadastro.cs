using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowManagement.Interfaces
{
    public interface ICadastro<T>
    {
        void Adicionar(T item);
        void Remover(Guid id);
        void Atualizar(Guid id, T item); 
        List<T> Listar();
    }
}
