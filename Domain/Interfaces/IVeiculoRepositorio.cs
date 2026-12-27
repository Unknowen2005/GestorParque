using GestaoParque.Domain.Entidades;

namespace GestaoParque.Domain.Interfaces;

public interface IVeiculoRepositorio
{
    Veiculo? ObterPorMatricula(string matricula);
    List<Veiculo> Listar();
    void Adicionar(Veiculo veiculo);
    void Guardar();
}
