using Estoque.Domain;
using Microsoft.EntityFrameworkCore;

namespace Estoque.Data;

public class EletrodomesticoRepository(EstoqueContext context) : Repository<Eletrodomestico>(context)
{
    public override Task<List<Eletrodomestico>> ListarAsync() =>
        Entidades.AsNoTracking().Include(e => e.Categoria).OrderBy(e => e.Modelo).ToListAsync();
}
