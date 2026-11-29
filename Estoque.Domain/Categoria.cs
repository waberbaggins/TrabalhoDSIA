namespace Estoque.Domain;

public class Categoria
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public DateOnly DataCadastro { get; set; }
    public ICollection<Eletrodomestico> Eletrodomesticos { get; } = new List<Eletrodomestico>();
}
