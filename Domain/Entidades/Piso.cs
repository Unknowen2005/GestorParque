using GestaoParque.Domain.Enumeracoes;

namespace GestaoParque.Domain.Entidades;

public class Piso
{
    private readonly List<Lugar> _lugares = new();

    public int Id { get; private set; }
    public int Numero { get; private set; }
    public int Capacidade { get; private set; }
    public IReadOnlyCollection<Lugar> Lugares => _lugares;

    private Piso() { }

    public Piso(int numero, int capacidade)
    {
        if (numero is < 1 or > 3) throw new ArgumentException("O piso deve ser 1, 2 ou 3.");
        Numero = numero;
        AlterarCapacidade(capacidade);
    }

    public void AlterarCapacidade(int capacidade)
    {
        if (capacidade < 0 || capacidade < _lugares.Count(l => l.Activo))
            throw new ArgumentException("Capacidade inferior ao número de lugares existentes.");
        Capacidade = capacidade;
    }

    public void AdicionarLugar(Lugar lugar)
    {
        if (_lugares.Count(l => l.Activo) >= Capacidade) throw new InvalidOperationException("O piso está na capacidade máxima.");
        if (_lugares.Any(l => l.Codigo == lugar.Codigo)) throw new InvalidOperationException("O código já existe.");
        _lugares.Add(lugar);
    }

    public void RemoverLugar(Lugar lugar)
    {
        if (!_lugares.Contains(lugar)) throw new InvalidOperationException("O lugar não pertence a este piso.");
        lugar.Desactivar(); // preserva o histórico
    }

    public List<Lugar> ConsultarLugaresDisponiveis() => _lugares.Where(l => l.EstaDisponivel()).ToList();
}
