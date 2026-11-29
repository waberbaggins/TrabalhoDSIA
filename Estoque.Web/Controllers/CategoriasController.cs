using Estoque.Domain;
using Estoque.Service;
using Estoque.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Estoque.Web.Controllers;

[AutoValidateAntiforgeryToken]
public class CategoriasController(CategoriaService service) : Controller
{
    public async Task<IActionResult> Index() => View(await service.ListarAsync());

    [HttpGet]
    public IActionResult Criar() => View("Formulario", new CategoriaForm());

    [HttpPost]
    public async Task<IActionResult> Criar(CategoriaForm form)
    {
        if (!ModelState.IsValid)
            return View("Formulario", form);

        await service.CriarAsync(form.Nome, form.Descricao ?? string.Empty);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var categoria = await service.BuscarAsync(id);
        if (categoria is null)
            return NotFound();

        return View("Formulario", new CategoriaForm { Nome = categoria.Nome, Descricao = categoria.Descricao });
    }

    [HttpPost]
    public async Task<IActionResult> Editar(int id, CategoriaForm form)
    {
        if (!ModelState.IsValid)
            return View("Formulario", form);

        if (!await service.EditarAsync(id, form.Nome, form.Descricao ?? string.Empty))
            return NotFound();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Excluir(int id)
    {
        var categoria = await service.BuscarAsync(id);
        return categoria is null ? NotFound() : View(categoria);
    }

    [HttpPost, ActionName(nameof(Excluir))]
    public async Task<IActionResult> ConfirmarExclusao(int id)
    {
        try
        {
            if (!await service.ExcluirAsync(id))
                return NotFound();
        }
        catch (RegraDeNegocioException ex)
        {
            TempData["Erro"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
