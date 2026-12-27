using GestaoParque.Domain;
using GestaoParque.Domain.Entidades;
using GestaoParque.Domain.Enumeracoes;
using GestaoParque.Domain.Interfaces;

namespace GestaoParque.Application;

public class PagamentoServico
{
    private readonly IEstacionamentoRepositorio _estacionamentos;
    private readonly ILugarRepositorio _lugares;

    public PagamentoServico(IEstacionamentoRepositorio estacionamentos, ILugarRepositorio lugares)
    {
        _estacionamentos = estacionamentos;
        _lugares = lugares;
    }

    // Chamado quando o funcionário confirma que recebeu o valor integral
    public Estacionamento ConfirmarPagamento(string matricula)
    {
        var estacionamento = _estacionamentos.ObterEmAbertoPorMatricula(matricula)
            ?? throw new InvalidOperationException("Não existe sessão em aberto.");

        estacionamento.CriarPagamento().Confirmar();
        estacionamento.Concluir();

        var gestor = new GestorDeLugares(new ParqueEstacionamento(_lugares.ObterPisos()));
        gestor.LibertarLugar(estacionamento.Lugar);

        _estacionamentos.Guardar(); // uma única gravação para tudo
        return estacionamento;
    }

    public decimal ReceitaDoDia(DateTime dia) => _estacionamentos.ReceitaDoDia(dia);
}
