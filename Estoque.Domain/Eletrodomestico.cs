namespace Estoque.Domain;

public class Eletrodomestico
{
    public int Id { get; set; }
    public string Modelo { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int QuantidadeEmEstoque { get; set; }
    public int CategoriaId { get; set; }
    public Categoria Categoria { get; set; } = null!;
}
