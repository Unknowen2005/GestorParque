using GestaoParque.Application;
using GestaoParque.Domain.Enumeracoes;
using GestaoParque.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestaoParque.Controllers;

[AutoValidateAntiforgeryToken]
public class EstacionamentosController : Controller
{
    private readonly EstacionamentoServico _servico;
    private readonly PagamentoServico _pagamentos;
    private readonly IEstacionamentoRepositorio _estacionamentos;
    private readonly IVeiculoRepositorio _veiculos;

    public EstacionamentosController(EstacionamentoServico servico, PagamentoServico pagamentos,
        IEstacionamentoRepositorio estacionamentos, IVeiculoRepositorio veiculos)
    {
        _servico = servico;
        _pagamentos = pagamentos;
        _estacionamentos = estacionamentos;
        _veiculos = veiculos;
    }

    [HttpGet]
    public IActionResult Entrada(string? matricula) => View((object?)matricula);

    [HttpPost, ActionName("Entrada")]
    public IActionResult RegistarEntrada(string matricula)
    {
        if (string.IsNullOrWhiteSpace(matricula)) return Erro("Indique a matrícula.", nameof(Entrada));

        if (_veiculos.ObterPorMatricula(matricula) is null)
            return RedirectToAction("Registar", "Veiculos", new { matricula, voltarParaEntrada = true });

        try
        {
            var e = _servico.RegistarEntrada(matricula);
            return RedirectToAction(nameof(Bilhete), new { codigo = e.Bilhete.Codigo });
        }
        catch (InvalidOperationException ex) { return Erro(ex.Message, nameof(Entrada)); }
    }

    public IActionResult Bilhete(string codigo)
    {
        var e = _estacionamentos.ObterEmAbertoPorBilhete(codigo ?? "");
        return e is null ? Erro("Bilhete não encontrado.", nameof(Entrada)) : View(e);
    }

    [HttpGet]
    public IActionResult Saida() => View();

    [HttpPost]
    public IActionResult SaidaPorBilhete(string codigo)
    {
        try
        {
            var e = _servico.RegistarSaidaPorBilhete(codigo ?? "");
            return RedirectToAction(nameof(Pagamento), new { matricula = e.Veiculo.Matricula });
        }
        catch (InvalidOperationException ex) { return Erro(ex.Message, nameof(Saida)); }
    }

    // Bilhete perdido: primeiro mostra os dados do veículo
    [HttpPost]
    public IActionResult Confirmar(string matricula)
    {
        var e = _estacionamentos.ObterEmAbertoPorMatricula(matricula ?? "");
        return e is null ? Erro("Não existe sessão em aberto.", nameof(Saida)) : View(e);
    }

    [HttpPost]
    public IActionResult SaidaPorMatricula(string matricula, bool dadosConfirmados)
    {
        try
        {
            _servico.RegistarSaidaPorMatricula(matricula ?? "", dadosConfirmados);
            return RedirectToAction(nameof(Pagamento), new { matricula });
        }
        catch (InvalidOperationException ex) { return Erro(ex.Message, nameof(Saida)); }
    }

    [HttpGet]
    public IActionResult Pagamento(string matricula)
    {
        var e = _estacionamentos.ObterEmAbertoPorMatricula(matricula ?? "");
        return e?.Estado == EstadoEstacionamento.PendentePagamento
            ? View(e)
            : Erro("Não existe pagamento pendente.", nameof(Saida));
    }

    [HttpPost]
    public IActionResult ConfirmarPagamento(string matricula)
    {
        try { return View("Comprovativo", _pagamentos.ConfirmarPagamento(matricula ?? "")); }
        catch (InvalidOperationException ex) { return Erro(ex.Message, nameof(Saida)); }
    }

    private IActionResult Erro(string mensagem, string accao)
    {
        TempData["Erro"] = mensagem;
        return RedirectToAction(accao);
    }
}
