using GestaoParque.Domain.Entidades;
using GestaoParque.Domain.Enumeracoes;
using GestaoParque.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GestaoParque.Infrastructure.Repositorios;

public class VeiculoRepositorio : IVeiculoRepositorio
{
    private readonly ParqueDbContext _db;
    public VeiculoRepositorio(ParqueDbContext db) => _db = db;

    public Veiculo? ObterPorMatricula(string matricula)
    {
        var m = matricula.Trim().ToUpperInvariant();
        return _db.Veiculos.FirstOrDefault(v => v.Matricula == m);
    }

    public List<Veiculo> Listar() => _db.Veiculos.OrderBy(v => v.Matricula).ToList();
    public void Adicionar(Veiculo veiculo) => _db.Veiculos.Add(veiculo);

    public void Guardar() => _db.SaveChanges();
}
