using GestaoParque.Domain.Enumeracoes;

namespace GestaoParque.Domain.Entidades;

public class LugarDeficiente : Lugar
{
    private LugarDeficiente() { }
    public LugarDeficiente(string codigo) : base(codigo) { }

    public override bool Aceita(Veiculo veiculo) => veiculo is Carro { TemAutorizacaoEspecial: true };
    public override int Prioridade() => 2; // depois dos lugares normais
}
