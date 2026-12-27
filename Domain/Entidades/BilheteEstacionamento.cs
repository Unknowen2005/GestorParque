using GestaoParque.Domain.Enumeracoes;

namespace GestaoParque.Domain.Entidades;

public class BilheteEstacionamento
{
    public int Id { get; private set; }
    public string Codigo { get; private set; } = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
    public DateTime DataEmissao { get; private set; } = DateTime.Now;
}
