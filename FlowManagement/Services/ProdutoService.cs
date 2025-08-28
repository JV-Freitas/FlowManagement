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
    public class ProdutoService : ICadastro<Produto>
    {
        private readonly string path = "produtos.json";
        private List<Produto> produtos;

        private void Salvar()
        {
            JsonHelper.salvarJson(path, produtos);
        }

        public ProdutoService()
        {
            produtos = JsonHelper.LerJson<Produto>(path);
        }

        public void Adicionar(Produto produto)
        {
            produtos.Add(produto);
            Salvar();
            Console.WriteLine($"Produto {produto.Nome}adicionado com sucesso!");
        }

        public void Atualizar(Guid id, Produto produto)
        {
            var produtosExistentes = produtos.FirstOrDefault(x => x.Id == id);
            if (produtosExistentes != null)
            {
                produtosExistentes.Nome = produto.Nome;
                produtosExistentes.Preco = produto.Preco;
                Salvar();
                Console.WriteLine("Produto atualizado com sucesso!");
            }
            else
            {
                Console.WriteLine("Produto não encontrado");
            }
        }

        public List<Produto> Listar()
        {
            Console.WriteLine("Lista de produtos");
            return produtos;
        }

        public void Remover(Guid id)
        {
            var produtoExistente = produtos.FirstOrDefault(x => x.Id == id);
            if (produtoExistente != null)
            {
                produtos.Remove(produtoExistente);
                Salvar();
                Console.WriteLine($"Produto {produtoExistente.Nome} removido com sucesso!");
            }
            else
            {
                Console.WriteLine("Produto não encontrado");
            }
        }
    }
}
