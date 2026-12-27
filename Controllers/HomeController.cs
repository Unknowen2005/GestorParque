using GestaoParque.Application;
using Microsoft.AspNetCore.Mvc;

namespace GestaoParque.Controllers;

public class HomeController : Controller
{
    private readonly LugarServico _lugares;
    public HomeController(LugarServico lugares) => _lugares = lugares;

    public IActionResult Index() => View(_lugares.ObterParque());
}
