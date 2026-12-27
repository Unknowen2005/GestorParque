using GestaoParque.Domain.Enumeracoes;

namespace GestaoParque.Domain.Entidades;

public class Tarifario
{
    public int Id { get; private set; }
    public decimal TarifaCarroHora { get; private set; }
    public decimal TarifaMotocicloHora { get; private set; }
    public DateTime DataInicioVigencia { get; private set; }

    private Tarifario() { }

    public Tarifario(decimal tarifaCarroHora, decimal tarifaMotocicloHora, DateTime dataInicioVigencia)
    {
        if (tarifaCarroHora <= 0 || tarifaMotocicloHora <= 0) throw new ArgumentException("As tarifas devem ser positivas.");
        TarifaCarroHora = tarifaCarroHora;
        TarifaMotocicloHora = tarifaMotocicloHora;
        DataInicioVigencia = dataInicioVigencia;
    }

    public decimal ObterTarifaHora(Veiculo veiculo) => veiculo switch
    {
        Carro => TarifaCarroHora,
        Motociclo => TarifaMotocicloHora,
        _ => throw new ArgumentException("Tipo de veículo não suportado.")
    };
}
