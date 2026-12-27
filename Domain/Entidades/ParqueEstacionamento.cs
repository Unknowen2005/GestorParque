using GestaoParque.Domain.Enumeracoes;

namespace GestaoParque.Domain.Entidades;

public class ParqueEstacionamento
{
    private readonly List<Piso> _pisos;
    public IReadOnlyList<Piso> Pisos => _pisos;

    public ParqueEstacionamento(IEnumerable<Piso> pisos)
    {
        _pisos = pisos.OrderBy(p => p.Numero).ToList();
        if (!_pisos.Select(p => p.Numero).SequenceEqual(new[] { 1, 2, 3 }))
            throw new ArgumentException("O parque deve ter exactamente os pisos 1, 2 e 3.");
    }

    public int ConsultarDisponibilidade() => _pisos.Sum(p => p.ConsultarLugaresDisponiveis().Count);
}
