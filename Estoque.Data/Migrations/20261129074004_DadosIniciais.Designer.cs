using System;
using Estoque.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Estoque.Data.Migrations;

[DbContext(typeof(EstoqueContext))]
[Migration("20261129074004_DadosIniciais")]
partial class _20261129074004_DadosIniciais
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder
            .HasAnnotation("ProductVersion", "11.0.0")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);

        NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

        modelBuilder.Entity("Estoque.Domain.Categoria", b =>
            {
                var id = b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("integer");

                NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(id);

                b.Property<DateOnly>("DataCadastro")
                    .HasColumnType("date");

                b.Property<string>("Descricao")
                    .IsRequired()
                    .HasColumnType("text");

                b.Property<string>("Nome")
                    .IsRequired()
                    .HasColumnType("text");

                b.HasKey("Id");

                b.ToTable("Categorias");
            });

        modelBuilder.Entity("Estoque.Domain.Eletrodomestico", b =>
            {
                var id = b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("integer");

                NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(id);

                b.Property<int>("CategoriaId")
                    .HasColumnType("integer");

                b.Property<string>("Modelo")
                    .IsRequired()
                    .HasColumnType("text");

                b.Property<decimal>("Preco")
                    .HasPrecision(18, 2)
                    .HasColumnType("numeric(18,2)");

                b.Property<int>("QuantidadeEmEstoque")
                    .HasColumnType("integer");

                b.HasKey("Id");

                b.HasIndex("CategoriaId");

                b.ToTable("Eletrodomesticos");
            });

        modelBuilder.Entity("Estoque.Domain.Eletrodomestico", b =>
            {
                b.HasOne("Estoque.Domain.Categoria", "Categoria")
                    .WithMany("Eletrodomesticos")
                    .HasForeignKey("CategoriaId")
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();

                b.Navigation("Categoria");
            });

        modelBuilder.Entity("Estoque.Domain.Categoria", b =>
            {
                b.Navigation("Eletrodomesticos");
            });
#pragma warning restore 612, 618
    }
}
