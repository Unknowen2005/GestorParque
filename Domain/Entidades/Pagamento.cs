using GestaoParque.Domain.Enumeracoes;

namespace GestaoParque.Domain.Entidades;

public class Pagamento
{
    public int Id { get; private set; }
    public decimal Valor { get; private set; }
    public DateTime? DataHora { get; private set; }
    public MetodoPagamento Metodo { get; private set; } = MetodoPagamento.Dinheiro;
    public EstadoPagamento Estado { get; private set; } = EstadoPagamento.Pendente;

    private Pagamento() { }
    internal Pagamento(decimal valor) => Valor = valor;

    public void Confirmar()
    {
        if (Estado == EstadoPagamento.Confirmado) throw new InvalidOperationException("Pagamento já confirmado.");
        Estado = EstadoPagamento.Confirmado;
        DataHora = DateTime.Now;
    }
}
