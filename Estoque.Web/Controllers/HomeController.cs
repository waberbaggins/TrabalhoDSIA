using Microsoft.AspNetCore.Mvc;

namespace Estoque.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}
