using GestaoParque.Domain.Enumeracoes;

namespace GestaoParque.Domain.Entidades;

public class Motociclo : Veiculo
{
    private Motociclo() { }

    public Motociclo(string matricula, string marca, string modelo, string cor)
        : base(matricula, marca, modelo, cor) { }

    public override decimal CalcularTarifa(TimeSpan duracao, decimal tarifaHora) =>
        (decimal)duracao.Ticks / TimeSpan.TicksPerHour * tarifaHora;
}
