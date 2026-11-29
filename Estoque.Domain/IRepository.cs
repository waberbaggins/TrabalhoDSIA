using System.Linq.Expressions;

namespace Estoque.Domain;

public interface IRepository<T> where T : class
{
    Task<List<T>> ListarAsync();
    Task<T?> BuscarAsync(int id);
    Task<bool> ExisteAsync(Expression<Func<T, bool>> filtro);
    void Adicionar(T entidade);
    void Remover(T entidade);
    Task SalvarAsync();
}
