using System.Linq.Expressions;
using Estoque.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Estoque.Data;

public class Repository<T>(EstoqueContext context) : IRepository<T> where T : class
{
    protected DbSet<T> Entidades => context.Set<T>();

    public virtual Task<List<T>> ListarAsync() => Entidades.AsNoTracking().ToListAsync();

    public async Task<T?> BuscarAsync(int id) => await Entidades.FindAsync(id);

    public Task<bool> ExisteAsync(Expression<Func<T, bool>> filtro) => Entidades.AnyAsync(filtro);

    public void Adicionar(T entidade) => Entidades.Add(entidade);

    public void Remover(T entidade) => Entidades.Remove(entidade);

    public async Task SalvarAsync()
    {
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
               { ConstraintName: "FK_Eletrodomesticos_Categorias_CategoriaId",
                 SqlState: PostgresErrorCodes.RestrictViolation or PostgresErrorCodes.ForeignKeyViolation })
        {
            var exclusao = ex.Entries.Any(e => e.Entity is Categoria && e.State == EntityState.Deleted);
            throw new RegraDeNegocioException(exclusao
                ? RegraDeNegocioException.CategoriaEmUso
                : RegraDeNegocioException.CategoriaInvalida);
        }
    }
}
