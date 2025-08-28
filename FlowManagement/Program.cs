using FlowManagement.Models;
using FlowManagement.Services;

Menu();

static void Menu()
{
    ClienteService clienteService = new ClienteService();
    ProdutoService produtoService = new ProdutoService();

    Console.WriteLine("Sistema de cadastro");

    Console.WriteLine("1 - Cadastrar Cliente");
    Console.WriteLine("2 - Listar Cliente");
    Console.WriteLine("3 - Atualizar Cliente");
    Console.WriteLine("4 - Remover Cliente");
    Console.WriteLine("5 - Cadastrar Produto");
    Console.WriteLine("6 - Listar Produto");
    Console.WriteLine("7 - Atualizar Produto");
    Console.WriteLine("8 - Remover Produto");
    Console.WriteLine("0 - Sair");

    Console.Write("\nEscolha uma opção: ");

    var opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            CadastrarCliente(clienteService);
            break;
        case 2:
            ListarCliente(clienteService);
            break;
        case 3:
            AtualizarCliente(clienteService);
            break;
        case 4:
            RemoverCliente(clienteService);
            break;
        case 5:
            CadastrarProduto(produtoService);
            break;
        case 6:
            ListarProduto(produtoService);
            break;
        case 7:
            AtualizarProduto(produtoService);
            break;
        case 8:
            RemoverProduto(produtoService);
            break;
        case 0:
            Console.WriteLine("Saindo...");
            return;
        default:
            Console.WriteLine("Opção inválida");
            break;
    }
}

static void CadastrarCliente(ClienteService clienteService)
{
    var cliente = new Cliente();
    cliente.Id = Guid.NewGuid();
    Console.Write("Nome: ");
    cliente.Nome = Console.ReadLine();
    Console.Write("Email: ");
    cliente.Email = Console.ReadLine();
    Console.Write("Contato: ");
    cliente.Contato = Console.ReadLine();
    Console.Write("Documento: ");
    cliente.Documento = Console.ReadLine();
    clienteService.Adicionar(cliente);

    Thread.Sleep(2000);
    Console.Clear();
    Menu();
}

static void ListarCliente(ClienteService clienteService)
{
    var clientes = clienteService.Listar();
    foreach (var cliente in clientes)
    {
        Console.WriteLine($"- {cliente.Nome} | {cliente.Documento} | {cliente.Email}");
    }

    Console.WriteLine("\n Voltar ao menu principal");
    Console.ReadKey();

    Console.Clear();
    Menu();
}

static void AtualizarCliente(ClienteService clienteService)
{
    Console.Write("ID do cliente: ");
    Guid id = Guid.Parse(Console.ReadLine());
    var cliente = new Cliente();
    Console.Write("Nome: "); cliente.Nome = Console.ReadLine()!;
    Console.Write("Email: "); cliente.Email = Console.ReadLine()!;
    Console.Write("Contato: "); cliente.Contato = Console.ReadLine()!;
    clienteService.Atualizar(id, cliente);

    Thread.Sleep(2000);
    Console.Clear();
    Menu();
}

static void RemoverCliente(ClienteService clienteService)
{
    Console.Write("ID do cliente: ");
    Guid id = Guid.Parse(Console.ReadLine());
    clienteService.Remover(id);

    Thread.Sleep(2000);
    Console.Clear();
    Menu();
}

static void CadastrarProduto(ProdutoService produtoService)
{
    var produto = new Produto();
    produto.Id = Guid.NewGuid();
    Console.Write("Nome: ");
    produto.Nome = Console.ReadLine();
    Console.Write("Preço: ");
    produto.Preco = double.Parse(Console.ReadLine());
    produtoService.Adicionar(produto);

    Thread.Sleep(2000);
    Console.Clear();
    Menu();
}

static void ListarProduto(ProdutoService produtoService)
{
    var produtos = produtoService.Listar();
    foreach (var produto in produtos)
    {
        Console.WriteLine($"- {produto.Nome} | R${produto.Preco.ToString("C2")} ");
    }

    Console.WriteLine("\n Voltar ao menu principal");
    Console.ReadKey();

    Console.Clear();
    Menu();
}

static void AtualizarProduto(ProdutoService produtoService)
{
    Console.Write("ID do produto: ");
    Guid id = Guid.Parse(Console.ReadLine());
    var produto = new Produto();
    Console.Write("Nome: "); produto.Nome = Console.ReadLine()!;
    Console.Write("Preço: "); produto.Preco = double.Parse(Console.ReadLine()!);

    produtoService.Atualizar(id, produto);

    Thread.Sleep(2000);
    Console.Clear();
    Menu();
}

static void RemoverProduto(ProdutoService produtoService)
{
    Console.Write("ID do produto: ");
    Guid id = Guid.Parse(Console.ReadLine());
    produtoService.Remover(id);

    Thread.Sleep(2000);
    Console.Clear();
    Menu();
}