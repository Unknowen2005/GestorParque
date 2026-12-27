using GestaoParque.Domain.Enumeracoes;

namespace GestaoParque.Domain.Entidades;

public class Carro : Veiculo
{
    public bool TemAutorizacaoEspecial { get; private set; }

    private Carro() { }

    public Carro(string matricula, string marca, string modelo, string cor, bool temAutorizacaoEspecial = false)
        : base(matricula, marca, modelo, cor) => TemAutorizacaoEspecial = temAutorizacaoEspecial;

    public override decimal CalcularTarifa(TimeSpan duracao, decimal tarifaHora) =>
        (decimal)duracao.Ticks / TimeSpan.TicksPerHour * tarifaHora;
}
