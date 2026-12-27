using GestaoParque.Domain.Entidades;
using GestaoParque.Domain.Enumeracoes;
using GestaoParque.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GestaoParque.Infrastructure.Repositorios;

public class LugarRepositorio : ILugarRepositorio
{
    private readonly ParqueDbContext _db;
    public LugarRepositorio(ParqueDbContext db) => _db = db;

    public List<Piso> ObterPisos() => _db.Pisos.Include(p => p.Lugares).OrderBy(p => p.Numero).ToList();

    public bool CodigoExiste(string codigo)
    {
        var c = codigo.Trim().ToUpperInvariant();
        return _db.Lugares.Any(l => l.Codigo == c);
    }

    public void Guardar() => _db.SaveChanges();
}
