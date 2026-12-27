using GestaoParque.Domain.Enumeracoes;

namespace GestaoParque.Domain.Entidades;

public class Estacionamento
{
    public int Id { get; private set; }
    public Veiculo Veiculo { get; private set; } = null!;
    public Lugar Lugar { get; private set; } = null!;
    public Tarifario Tarifario { get; private set; } = null!;
    public BilheteEstacionamento Bilhete { get; private set; } = null!;
    public Pagamento? Pagamento { get; private set; }
    public DateTime DataHoraEntrada { get; private set; }
    public DateTime? DataHoraSaida { get; private set; }
    public decimal TarifaHoraAplicada { get; private set; }
    public decimal ValorDevido { get; private set; }
    public bool BilheteApresentadoNaSaida { get; private set; }
    public EstadoEstacionamento Estado { get; private set; }

    private Estacionamento() { }

    public Estacionamento(Veiculo veiculo, Lugar lugar, Tarifario tarifario)
    {
        Veiculo = veiculo;
        Lugar = lugar;
        Tarifario = tarifario;
        TarifaHoraAplicada = tarifario.ObterTarifaHora(veiculo);
        DataHoraEntrada = DateTime.Now;
        Bilhete = new BilheteEstacionamento();
        Estado = EstadoEstacionamento.Activo;
    }

    public TimeSpan CalcularDuracao() => (DataHoraSaida ?? DateTime.Now) - DataHoraEntrada;

    public decimal CalcularValor() => Math.Round(
        Veiculo.CalcularTarifa(CalcularDuracao(), TarifaHoraAplicada), 2, MidpointRounding.AwayFromZero);

    public void RegistarSaida(bool bilheteApresentado)
    {
        Exigir(EstadoEstacionamento.Activo);
        DataHoraSaida = DateTime.Now;
        ValorDevido = CalcularValor();
        BilheteApresentadoNaSaida = bilheteApresentado;
        Estado = EstadoEstacionamento.PendentePagamento;
    }

    public Pagamento CriarPagamento()
    {
        Exigir(EstadoEstacionamento.PendentePagamento);
        return Pagamento ??= new Pagamento(ValorDevido);
    }

    public void Concluir()
    {
        Exigir(EstadoEstacionamento.PendentePagamento);
        if (Pagamento?.Estado != EstadoPagamento.Confirmado)
            throw new InvalidOperationException("O pagamento não foi confirmado.");
        Estado = EstadoEstacionamento.Concluido;
    }

    private void Exigir(EstadoEstacionamento esperado)
    {
        if (Estado != esperado) throw new InvalidOperationException($"Operação inválida no estado {Estado}.");
    }
}
