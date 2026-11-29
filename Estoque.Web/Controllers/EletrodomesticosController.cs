using Estoque.Domain;
using Estoque.Service;
using Estoque.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Estoque.Web.Controllers;

[AutoValidateAntiforgeryToken]
public class EletrodomesticosController(EletrodomesticoService produtos, CategoriaService categorias) : Controller
{
    public async Task<IActionResult> Index() => View(await produtos.ListarAsync());

    private async Task<ViewResult> FormularioAsync(EletrodomesticoForm form)
    {
        var opcoes = (await categorias.ListarAsync()).OrderBy(c => c.Nome).ThenBy(c => c.Id);
        ViewBag.Categorias = new SelectList(opcoes, nameof(Categoria.Id), nameof(Categoria.Nome), form.CategoriaId);
        return View("Formulario", form);
    }

    [HttpGet]
    public Task<ViewResult> Criar() => FormularioAsync(new EletrodomesticoForm());

    [HttpPost]
    public async Task<IActionResult> Criar(EletrodomesticoForm form)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await produtos.CriarAsync(form.Modelo, form.Preco!.Value, form.QuantidadeEmEstoque!.Value, form.CategoriaId!.Value);
                return RedirectToAction(nameof(Index));
            }
            catch (RegraDeNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }
        return await FormularioAsync(form);
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var produto = await produtos.BuscarAsync(id);
        if (produto is null)
            return NotFound();

        return await FormularioAsync(new EletrodomesticoForm
        {
            Modelo = produto.Modelo,
            Preco = produto.Preco,
            QuantidadeEmEstoque = produto.QuantidadeEmEstoque,
            CategoriaId = produto.CategoriaId
        });
    }

    [HttpPost]
    public async Task<IActionResult> Editar(int id, EletrodomesticoForm form)
    {
        if (ModelState.IsValid)
        {
            try
            {
                if (!await produtos.EditarAsync(id, form.Modelo, form.Preco!.Value, form.QuantidadeEmEstoque!.Value, form.CategoriaId!.Value))
                    return NotFound();

                return RedirectToAction(nameof(Index));
            }
            catch (RegraDeNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }
        return await FormularioAsync(form);
    }

    [HttpGet]
    public async Task<IActionResult> Excluir(int id)
    {
        var produto = await produtos.BuscarAsync(id);
        return produto is null ? NotFound() : View(produto);
    }

    [HttpPost, ActionName(nameof(Excluir))]
    public async Task<IActionResult> ConfirmarExclusao(int id)
    {
        if (!await produtos.ExcluirAsync(id))
            return NotFound();

        return RedirectToAction(nameof(Index));
    }
}
