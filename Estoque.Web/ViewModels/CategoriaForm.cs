using System.ComponentModel.DataAnnotations;

namespace Estoque.Web.ViewModels;

public class CategoriaForm
{
    [Required(ErrorMessage = "Informe o nome da categoria.")]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "Descrição")]
    public string? Descricao { get; set; }
}
