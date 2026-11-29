using Estoque.Domain;
using Estoque.Service;
using Estoque.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Estoque.Web.Controllers.Api;

[ApiController]
[Area("Api")]
[Route("api/[controller]")]
public class EletrodomesticosController(EletrodomesticoService produtos) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar() =>
        Ok((await produtos.ListarAsync()).Select(Resposta));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Buscar(int id)
    {
        var produto = await produtos.BuscarAsync(id);
        return produto is null ? NotFound() : Ok(Resposta(produto));
    }

    [HttpPost]
    public async Task<IActionResult> Criar(EletrodomesticoForm dados)
    {
        try
        {
            var produto = await produtos.CriarAsync(dados.Modelo, dados.Preco!.Value,
                dados.QuantidadeEmEstoque!.Value, dados.CategoriaId!.Value);
            return CreatedAtAction(nameof(Buscar), new { id = produto.Id }, Resposta(produto));
        }
        catch (RegraDeNegocioException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Editar(int id, EletrodomesticoForm dados)
    {
        try
        {
            var atualizado = await produtos.EditarAsync(id, dados.Modelo, dados.Preco!.Value,
                dados.QuantidadeEmEstoque!.Value, dados.CategoriaId!.Value);
            return atualizado ? NoContent() : NotFound();
        }
        catch (RegraDeNegocioException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id) =>
        await produtos.ExcluirAsync(id) ? NoContent() : NotFound();

    private static object Resposta(Eletrodomestico produto) => new
    {
        produto.Id,
        produto.Modelo,
        produto.Preco,
        produto.QuantidadeEmEstoque,
        produto.CategoriaId
    };
}
