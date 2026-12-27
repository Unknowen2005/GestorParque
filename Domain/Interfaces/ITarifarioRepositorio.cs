using GestaoParque.Domain.Entidades;

namespace GestaoParque.Domain.Interfaces;

public interface ITarifarioRepositorio
{
    Tarifario? ObterEmVigor(DateTime momento);
    void Adicionar(Tarifario tarifario);
    void Guardar();
}
