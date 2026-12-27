using GestaoParque.Domain.Entidades;

namespace GestaoParque.Domain;

public class GestorDeLugares
{
    private readonly ParqueEstacionamento _parque;

    public GestorDeLugares(ParqueEstacionamento parque) => _parque = parque;

    public Lugar? LocalizarLugarDisponivel(Veiculo veiculo) =>
        _parque.Pisos // já ordenados por número
            .SelectMany(p => p.ConsultarLugaresDisponiveis()
                .OrderBy(l => l.Prioridade())
                .ThenBy(l => l.Codigo, StringComparer.Ordinal))
            .FirstOrDefault(l => l.Aceita(veiculo));

    public Lugar? AtribuirLugar(Veiculo veiculo)
    {
        var lugar = LocalizarLugarDisponivel(veiculo);
        lugar?.Ocupar();
        return lugar;
    }

    public void LibertarLugar(Lugar lugar) => lugar.Libertar();
}
