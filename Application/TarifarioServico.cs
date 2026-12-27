using GestaoParque.Domain;
using GestaoParque.Domain.Entidades;
using GestaoParque.Domain.Enumeracoes;
using GestaoParque.Domain.Interfaces;

namespace GestaoParque.Application;

public class TarifarioServico
{
    private readonly ITarifarioRepositorio _tarifarios;
    public TarifarioServico(ITarifarioRepositorio tarifarios) => _tarifarios = tarifarios;

    public Tarifario? ObterEmVigor() => _tarifarios.ObterEmVigor(DateTime.Now);

    // Um novo tarifário não altera as sessões já iniciadas
    public void Criar(decimal carroHora, decimal motocicloHora)
    {
        _tarifarios.Adicionar(new Tarifario(carroHora, motocicloHora, DateTime.Now));
        _tarifarios.Guardar();
    }
}
