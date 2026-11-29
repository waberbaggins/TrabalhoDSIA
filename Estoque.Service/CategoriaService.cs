using Estoque.Domain;

namespace Estoque.Service;

public class CategoriaService(IRepository<Categoria> categorias, IRepository<Eletrodomestico> produtos)
{
    public Task<List<Categoria>> ListarAsync() => categorias.ListarAsync();

    public Task<Categoria?> BuscarAsync(int id) => categorias.BuscarAsync(id);

    public async Task<Categoria> CriarAsync(string nome, string descricao)
    {
        var categoria = new Categoria
        {
            Nome = nome,
            Descricao = descricao,
            DataCadastro = DateOnly.FromDateTime(DateTime.Today)
        };
        categorias.Adicionar(categoria);
        await categorias.SalvarAsync();
        return categoria;
    }

    public async Task<bool> EditarAsync(int id, string nome, string descricao)
    {
        var categoria = await categorias.BuscarAsync(id);
        if (categoria is null)
            return false;

        categoria.Nome = nome;
        categoria.Descricao = descricao;
        await categorias.SalvarAsync();
        return true;
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        var categoria = await categorias.BuscarAsync(id);
        if (categoria is null)
            return false;

        if (await produtos.ExisteAsync(e => e.CategoriaId == id))
            throw new RegraDeNegocioException(RegraDeNegocioException.CategoriaEmUso);

        categorias.Remover(categoria);
        await categorias.SalvarAsync();
        return true;
    }
}
