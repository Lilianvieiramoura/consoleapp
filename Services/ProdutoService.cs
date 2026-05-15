using Estoque.Models;

namespace Estoque.Service;

public class ProdutoService
{
    private List<Produto> produtos = new List<Produto>();
    public int IdAtual = 1;

    public void Adicionar()
    {
        Produto p = new Produto();

        p.Id = IdAtual++;

        Console.Write("Nome: ");
        p.Nome = Console.ReadLine();

        Console.Write("Marca: ");
        p.Marca = Console.ReadLine();

        Console.Write("Valor: ");
        p.Valor = decimal.Parse(Console.ReadLine());

        Console.Write("Quantidade: ");
        p.Quantidade = int.Parse(Console.ReadLine());

        produtos.Add(p);

        Console.WriteLine("Produto cadastrado! ✅");
    }

    public void Listar()
    {
        Console.WriteLine("\n Lista de Produtos: ");

        if (produtos.Count == 0)
        {
            Console.WriteLine("Nenhum produto cadastrado");
            return;
        }

        foreach(var p in produtos)
        {
            Console.WriteLine($"ID: {p.Id} | {p.Nome.ToUpper()} - {p.Marca.ToUpper()} | R$ {p.Valor} | Qtd: {p.Quantidade}");
        }
    }

    public void Atualizar()
    {
        Console.Write("Digite o ID: ");
        int id = int.Parse(Console.ReadLine());

        var produto = produtos.FirstOrDefault(p => p.Id == id);

        if (produto == null)
        {
            Console.WriteLine("❌ Produto não encontrado");
            return;
        }

        Console.Write("Novo nome: ");
        produto.Nome = Console.ReadLine();

        Console.Write("Nova marca: ");
        produto.Marca = Console.ReadLine();

        Console.Write("Novo valor: ");
        produto.Valor = decimal.Parse(Console.ReadLine());

        Console.Write("Nova quantidade: ");
        produto.Quantidade = int.Parse(Console.ReadLine());

        Console.WriteLine("Produto atualizado! ✅");
    }

    public void Remover()
    {
        Console.Write("Digite o ID: ");

        int id = int.Parse(Console.ReadLine());

        var produto = produtos.FirstOrDefault(p => p.Id == id);

        if (produto == null)
        {
            Console.WriteLine("Produto não encontrado");
            return;
        }

        produtos.Remove(produto);
        Console.WriteLine("Produto removido! ✅");
    }
}