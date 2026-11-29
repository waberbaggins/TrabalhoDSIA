using Estoque.Domain;
using Microsoft.EntityFrameworkCore;

namespace Estoque.Data;

public class EstoqueContext(DbContextOptions<EstoqueContext> options) : DbContext(options)
{
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Eletrodomestico> Eletrodomesticos => Set<Eletrodomestico>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var produto = modelBuilder.Entity<Eletrodomestico>();
        produto.Property(e => e.Preco).HasPrecision(18, 2);
        produto.HasOne(e => e.Categoria)
            .WithMany(c => c.Eletrodomesticos)
            .HasForeignKey(e => e.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
