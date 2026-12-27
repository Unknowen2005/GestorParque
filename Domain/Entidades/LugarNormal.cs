using GestaoParque.Domain.Enumeracoes;

namespace GestaoParque.Domain.Entidades;

public class LugarNormal : Lugar
{
    private LugarNormal() { }
    public LugarNormal(string codigo) : base(codigo) { }

    public override bool Aceita(Veiculo veiculo) => veiculo is Carro;
}
