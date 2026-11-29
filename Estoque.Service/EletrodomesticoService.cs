using Estoque.Domain;

namespace Estoque.Service;

public class EletrodomesticoService(IRepository<Eletrodomestico> produtos, IRepository<Categoria> categorias)
{
    public Task<List<Eletrodomestico>> ListarAsync() => produtos.ListarAsync();

    public Task<Eletrodomestico?> BuscarAsync(int id) => produtos.BuscarAsync(id);

    public async Task<bool> ExcluirAsync(int id)
    {
        var produto = await produtos.BuscarAsync(id);
        if (produto is null)
            return false;

        produtos.Remover(produto);
        await produtos.SalvarAsync();
        return true;
    }

    public async Task<Eletrodomestico> CriarAsync(string modelo, decimal preco, int quantidade, int categoriaId)
    {
        await ValidarAsync(preco, quantidade, categoriaId);
        var produto = new Eletrodomestico
        {
            Modelo = modelo,
            Preco = preco,
            QuantidadeEmEstoque = quantidade,
            CategoriaId = categoriaId
        };
        produtos.Adicionar(produto);
        await produtos.SalvarAsync();
        return produto;
    }

    public async Task<bool> EditarAsync(int id, string modelo, decimal preco, int quantidade, int categoriaId)
    {
        var produto = await produtos.BuscarAsync(id);
        if (produto is null)
            return false;

        await ValidarAsync(preco, quantidade, categoriaId);
        produto.Modelo = modelo;
        produto.Preco = preco;
        produto.QuantidadeEmEstoque = quantidade;
        produto.CategoriaId = categoriaId;
        await produtos.SalvarAsync();
        return true;
    }

    private async Task ValidarAsync(decimal preco, int quantidade, int categoriaId)
    {
        if (preco < 0)
            throw new RegraDeNegocioException("O preço deve ser maior ou igual a zero.");

        if (preco > 9999999999999999.99m || decimal.Round(preco, 2) != preco)
            throw new RegraDeNegocioException("Informe um preço com até 16 dígitos inteiros e duas casas decimais.");

        if (quantidade < 0)
            throw new RegraDeNegocioException("A quantidade em estoque deve ser maior ou igual a zero.");

        if (!await categorias.ExisteAsync(c => c.Id == categoriaId))
            throw new RegraDeNegocioException(RegraDeNegocioException.CategoriaInvalida);
    }
}
