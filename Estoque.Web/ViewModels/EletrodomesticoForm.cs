using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Estoque.Web.ViewModels;

public class EletrodomesticoForm
{
    [Required(ErrorMessage = "Informe o modelo.")]
    public string Modelo { get; set; } = string.Empty;

    [Display(Name = "Preço (R$)")]
    [Required(ErrorMessage = "Informe o preço.")]
    public decimal? Preco { get; set; }

    [Display(Name = "Quantidade em estoque")]
    [Required(ErrorMessage = "Informe a quantidade em estoque.")]
    public int? QuantidadeEmEstoque { get; set; }

    [Display(Name = "Categoria")]
    [Required(ErrorMessage = "Selecione uma categoria.")]
    public int? CategoriaId { get; set; }
}
