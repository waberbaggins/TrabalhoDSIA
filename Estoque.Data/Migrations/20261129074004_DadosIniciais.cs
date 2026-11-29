using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Estoque.Data.Migrations;

public partial class _20261129074004_DadosIniciais : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            LOCK TABLE "Categorias", "Eletrodomesticos" IN SHARE ROW EXCLUSIVE MODE;
            DO $$
            BEGIN
                IF NOT EXISTS (SELECT 1 FROM "Categorias") THEN
                    WITH categorias AS (
                        INSERT INTO "Categorias" ("Nome", "Descricao", "DataCadastro")
                        VALUES ('Refrigeração', 'Geladeiras e freezers', CURRENT_DATE),
                               ('Lavanderia', 'Lavadoras e secadoras', CURRENT_DATE),
                               ('Cozinha', 'Eletrodomésticos para preparo de alimentos', CURRENT_DATE)
                        RETURNING "Id", "Nome"
                    )
                    INSERT INTO "Eletrodomesticos" ("CategoriaId", "Modelo", "Preco", "QuantidadeEmEstoque")
                    SELECT c."Id", p.modelo, p.preco, p.quantidade
                    FROM categorias c
                    JOIN (VALUES ('Refrigeração', 'Geladeira duplex 375 L', 2899.90, 3),
                                 ('Lavanderia', 'Lavadora 12 kg', 1799.00, 0))
                         AS p(categoria, modelo, preco, quantidade) ON p.categoria = c."Nome";
                END IF;
            END $$;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
    }
}
