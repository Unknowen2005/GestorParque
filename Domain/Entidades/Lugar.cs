using GestaoParque.Domain.Enumeracoes;

namespace GestaoParque.Domain.Entidades;

public abstract class Lugar
{
    public int Id { get; private set; }
    public string Codigo { get; private set; } = null!;
    public EstadoLugar Estado { get; private set; } = EstadoLugar.Livre;
    public bool Activo { get; private set; } = true;

    protected Lugar() { }
    protected Lugar(string codigo) => AlterarCodigo(codigo);

    public bool EstaDisponivel() => Activo && Estado == EstadoLugar.Livre;
    public abstract bool Aceita(Veiculo veiculo);
    public virtual int Prioridade() => 1;

    public void Ocupar()
    {
        if (!EstaDisponivel()) throw new InvalidOperationException("O lugar não está disponível.");
        Estado = EstadoLugar.Ocupado;
    }

    public void Libertar() => Estado = EstadoLugar.Livre;

    public void Desactivar()
    {
        if (Estado == EstadoLugar.Ocupado) throw new InvalidOperationException("Não é possível remover um lugar ocupado.");
        Activo = false;
    }

    public void AlterarCodigo(string codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo)) throw new ArgumentException("O código é obrigatório.");
        Codigo = codigo.Trim().ToUpperInvariant();
    }
}
