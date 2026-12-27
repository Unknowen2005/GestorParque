using GestaoParque.Domain.Entidades;
using GestaoParque.Domain.Enumeracoes;
using GestaoParque.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GestaoParque.Infrastructure.Repositorios;

public class TarifarioRepositorio : ITarifarioRepositorio
{
    private readonly ParqueDbContext _db;
    public TarifarioRepositorio(ParqueDbContext db) => _db = db;

    public Tarifario? ObterEmVigor(DateTime momento) => _db.Tarifarios
        .Where(t => t.DataInicioVigencia <= momento)
        .OrderByDescending(t => t.DataInicioVigencia)
        .FirstOrDefault();

    public void Adicionar(Tarifario tarifario) => _db.Tarifarios.Add(tarifario);

    public void Guardar() => _db.SaveChanges();
}
