using GestaoParque.Domain.Entidades;

namespace GestaoParque.Domain.Interfaces;

public interface ILugarRepositorio
{
    List<Piso> ObterPisos();
    bool CodigoExiste(string codigo);
    void Guardar();
}
