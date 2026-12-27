using GestaoParque.Domain.Entidades;
using GestaoParque.Domain.Interfaces;
using GestaoParque.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GestaoParque.Controllers;

[AutoValidateAntiforgeryToken]
public class VeiculosController : Controller
{
    private readonly IVeiculoRepositorio _veiculos;
    public VeiculosController(IVeiculoRepositorio veiculos) => _veiculos = veiculos;

    public IActionResult Index() => View(_veiculos.Listar());

    [HttpGet]
    public IActionResult Registar(string? matricula, bool voltarParaEntrada = false) =>
        View(new VeiculoViewModel { Matricula = matricula ?? "", VoltarParaEntrada = voltarParaEntrada });

    [HttpPost]
    public IActionResult Registar(VeiculoViewModel m)
    {
        if (ModelState.IsValid && _veiculos.ObterPorMatricula(m.Matricula) is not null)
            ModelState.AddModelError(nameof(m.Matricula), "Esta matrícula já está registada.");
        if (!ModelState.IsValid) return View(m);

        Veiculo veiculo = m.Tipo == "Motociclo"
            ? new Motociclo(m.Matricula, m.Marca, m.Modelo, m.Cor)
            : new Carro(m.Matricula, m.Marca, m.Modelo, m.Cor, m.TemAutorizacaoEspecial);
        _veiculos.Adicionar(veiculo);
        _veiculos.Guardar();

        TempData["Mensagem"] = $"Veículo {veiculo.Matricula} registado.";
        return m.VoltarParaEntrada
            ? RedirectToAction("Entrada", "Estacionamentos", new { matricula = veiculo.Matricula })
            : RedirectToAction(nameof(Index));
    }
}
