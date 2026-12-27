using GestaoParque.Domain.Enumeracoes;

namespace GestaoParque.Domain.Entidades;

public abstract class Veiculo
{
    public int Id { get; private set; }
    public string Matricula { get; private set; } = null!;
    public string Marca { get; private set; } = null!;
    public string Modelo { get; private set; } = null!;
    public string Cor { get; private set; } = null!;

    protected Veiculo() { } // usado pelo Entity Framework

    protected Veiculo(string matricula, string marca, string modelo, string cor)
    {
        Matricula = Obrigatorio(matricula, "matrícula").ToUpperInvariant();
        Marca = Obrigatorio(marca, "marca");
        Modelo = Obrigatorio(modelo, "modelo");
        Cor = Obrigatorio(cor, "cor");
    }

    public abstract decimal CalcularTarifa(TimeSpan duracao, decimal tarifaHora);

    private static string Obrigatorio(string valor, string campo) =>
        string.IsNullOrWhiteSpace(valor)
            ? throw new ArgumentException($"O campo {campo} é obrigatório.")
            : valor.Trim();
}
