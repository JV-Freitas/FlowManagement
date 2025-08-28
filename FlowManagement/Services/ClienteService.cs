using FlowManagement.Interfaces;
using FlowManagement.Models;
using FlowManagement.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowManagement.Services
{
    public class ClienteService: ICadastro<Cliente>
    {
        private readonly string path = "clientes.json";
        private List<Cliente> clientes;

        private void Salvar()
        {
            JsonHelper.salvarJson(path, clientes);
        }

        public ClienteService()
        {
            clientes = JsonHelper.LerJson<Cliente>(path);
        }

        public void Adicionar(Cliente cliente)
        {
            clientes.Add(cliente);
            Salvar();
            Console.WriteLine($"Cliente {cliente.Nome} adicionado com sucesso!");
        }

        public void Atualizar(Guid id, Cliente cliente)
        {
            var clienteExistente = clientes.FirstOrDefault(x => x.Id == id);
            if (clienteExistente != null) {
                clienteExistente.Nome = cliente.Nome;
                clienteExistente.Email = cliente.Email;
                clienteExistente.Contato = cliente.Contato;
                clienteExistente.Documento = cliente.Documento;
                Salvar();
                Console.WriteLine($"Cliente {cliente.Nome} atualizado com sucesso!");
            }
            else
            {
                Console.WriteLine("Cliente não encontrado");
            }
        }

        public List<Cliente> Listar()
        {
            return clientes;
        }

        public void Remover(Guid id)
        {
            var clienteExistente = clientes.FirstOrDefault(x => x.Id == id);
            if (clienteExistente != null)
            {
                clientes.Remove(clienteExistente);
                Salvar();
                Console.WriteLine($"Cliente {clienteExistente.Nome} removido com sucesso!");
            }
            else
            {
                Console.WriteLine("Cliente não encontrado");
            }
        }
    }
}
