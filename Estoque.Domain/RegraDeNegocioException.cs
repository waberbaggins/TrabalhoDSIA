namespace Estoque.Domain;

public class RegraDeNegocioException(string mensagem) : Exception(mensagem)
{
    public const string CategoriaEmUso = "A categoria possui eletrodomésticos vinculados.";
    public const string CategoriaInvalida = "Selecione uma categoria existente.";
}
