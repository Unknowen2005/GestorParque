using GestaoParque.Domain.Enumeracoes;

namespace GestaoParque.Domain.Entidades;

public class LugarMota : Lugar
{
    private LugarMota() { }
    public LugarMota(string codigo) : base(codigo) { }

    public override bool Aceita(Veiculo veiculo) => veiculo is Motociclo;
}
