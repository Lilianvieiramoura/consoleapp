namespace Estoque.Models;

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Marca { get; set; }
    public decimal Valor { get; set; }
    public int Quantidade { get; set; }
}