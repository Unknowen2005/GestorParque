using GestaoParque.Domain.Entidades;

namespace GestaoParque.Domain.Interfaces;

public interface IEstacionamentoRepositorio
{
    bool TemSessaoEmAberto(string matricula);
    Estacionamento? ObterEmAbertoPorMatricula(string matricula);
    Estacionamento? ObterEmAbertoPorBilhete(string codigo);
    decimal ReceitaDoDia(DateTime dia);
    void Adicionar(Estacionamento estacionamento);
    void Guardar();
}
