using GestaoParque.Domain;
using GestaoParque.Domain.Entidades;
using GestaoParque.Domain.Enumeracoes;
using GestaoParque.Domain.Interfaces;

namespace GestaoParque.Application;

public class EstacionamentoServico
{
    private readonly IVeiculoRepositorio _veiculos;
    private readonly ILugarRepositorio _lugares;
    private readonly IEstacionamentoRepositorio _estacionamentos;
    private readonly ITarifarioRepositorio _tarifarios;

    public EstacionamentoServico(IVeiculoRepositorio veiculos, ILugarRepositorio lugares,
        IEstacionamentoRepositorio estacionamentos, ITarifarioRepositorio tarifarios)
    {
        _veiculos = veiculos;
        _lugares = lugares;
        _estacionamentos = estacionamentos;
        _tarifarios = tarifarios;
    }

    public Estacionamento RegistarEntrada(string matricula)
    {
        var veiculo = _veiculos.ObterPorMatricula(matricula)
            ?? throw new InvalidOperationException("Veículo não registado.");

        if (_estacionamentos.TemSessaoEmAberto(veiculo.Matricula))
            throw new InvalidOperationException("O veículo já tem um estacionamento em aberto.");

        var tarifario = _tarifarios.ObterEmVigor(DateTime.Now)
            ?? throw new InvalidOperationException("Não existe tarifário em vigor.");

        var gestor = new GestorDeLugares(new ParqueEstacionamento(_lugares.ObterPisos()));
        var lugar = gestor.AtribuirLugar(veiculo)
            ?? throw new InvalidOperationException("Não há lugares compatíveis disponíveis.");

        var estacionamento = new Estacionamento(veiculo, lugar, tarifario);
        _estacionamentos.Adicionar(estacionamento);
        _estacionamentos.Guardar();
        return estacionamento;
    }

    public Estacionamento RegistarSaidaPorBilhete(string codigo) =>
        RegistarSaida(_estacionamentos.ObterEmAbertoPorBilhete(codigo), true);

    // Bilhete perdido: o funcionário tem de confirmar os dados do veículo
    public Estacionamento RegistarSaidaPorMatricula(string matricula, bool dadosConfirmados)
    {
        if (!dadosConfirmados) throw new InvalidOperationException("Confirme os dados do veículo.");
        return RegistarSaida(_estacionamentos.ObterEmAbertoPorMatricula(matricula), false);
    }

    private Estacionamento RegistarSaida(Estacionamento? estacionamento, bool bilheteApresentado)
    {
        if (estacionamento is null) throw new InvalidOperationException("Não existe sessão em aberto.");

        if (estacionamento.Estado == EstadoEstacionamento.Activo)
        {
            estacionamento.RegistarSaida(bilheteApresentado);
            _estacionamentos.Guardar();
        }
        return estacionamento; // se já estava pendente, mantém o mesmo valor
    }
}
