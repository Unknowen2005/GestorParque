using GestaoParque.Domain.Entidades;
using GestaoParque.Domain.Enumeracoes;
using GestaoParque.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GestaoParque.Infrastructure.Repositorios;

public class EstacionamentoRepositorio : IEstacionamentoRepositorio
{
    private readonly ParqueDbContext _db;
    public EstacionamentoRepositorio(ParqueDbContext db) => _db = db;

    private IQueryable<Estacionamento> EmAberto => _db.Estacionamentos
        .Include(e => e.Veiculo).Include(e => e.Lugar).Include(e => e.Tarifario)
        .Include(e => e.Bilhete).Include(e => e.Pagamento)
        .Where(e => e.Estado != EstadoEstacionamento.Concluido);

    public bool TemSessaoEmAberto(string matricula) => ObterEmAbertoPorMatricula(matricula) is not null;

    public Estacionamento? ObterEmAbertoPorMatricula(string matricula)
    {
        var m = matricula.Trim().ToUpperInvariant();
        return EmAberto.FirstOrDefault(e => e.Veiculo.Matricula == m);
    }

    public Estacionamento? ObterEmAbertoPorBilhete(string codigo)
    {
        var c = codigo.Trim().ToUpperInvariant();
        return EmAberto.FirstOrDefault(e => e.Bilhete.Codigo == c);
    }

    public decimal ReceitaDoDia(DateTime dia)
    {
        var inicio = dia.Date;
        var fim = inicio.AddDays(1);
        return _db.Pagamentos
            .Where(p => p.Estado == EstadoPagamento.Confirmado && p.DataHora >= inicio && p.DataHora < fim)
            .Sum(p => p.Valor);
    }

    public void Adicionar(Estacionamento estacionamento) => _db.Estacionamentos.Add(estacionamento);

    public void Guardar() => _db.SaveChanges();
}
