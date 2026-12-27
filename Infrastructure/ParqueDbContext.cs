using GestaoParque.Domain.Entidades;
using GestaoParque.Domain.Enumeracoes;
using Microsoft.EntityFrameworkCore;

namespace GestaoParque.Infrastructure;

public class ParqueDbContext : DbContext
{
    public ParqueDbContext(DbContextOptions<ParqueDbContext> options) : base(options) { }

    public DbSet<Piso> Pisos => Set<Piso>();
    public DbSet<Lugar> Lugares => Set<Lugar>();
    public DbSet<Veiculo> Veiculos => Set<Veiculo>();
    public DbSet<Estacionamento> Estacionamentos => Set<Estacionamento>();
    public DbSet<Tarifario> Tarifarios => Set<Tarifario>();
    public DbSet<Pagamento> Pagamentos => Set<Pagamento>();

    protected override void ConfigureConventions(ModelConfigurationBuilder builder) =>
        builder.Properties<decimal>().HavePrecision(10, 2);

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Piso>(p =>
        {
            p.Property(x => x.Numero);
            p.Property(x => x.Capacidade);
            p.HasIndex(x => x.Numero).IsUnique();
            p.HasMany(x => x.Lugares).WithOne().HasForeignKey("PisoId").IsRequired();
        });

        model.Entity<Lugar>(l =>
        {
            l.HasDiscriminator<string>("Tipo")
                .HasValue<LugarNormal>("Normal")
                .HasValue<LugarDeficiente>("Deficiente")
                .HasValue<LugarMota>("Mota");
            l.Property(x => x.Codigo).HasMaxLength(20);
            l.HasIndex(x => x.Codigo).IsUnique();
        });

        model.Entity<Veiculo>(v =>
        {
            v.HasDiscriminator<string>("Tipo")
                .HasValue<Carro>("Carro")
                .HasValue<Motociclo>("Motociclo");
            v.Property(x => x.Matricula).HasMaxLength(20);
            v.HasIndex(x => x.Matricula).IsUnique();
        });

        model.Entity<BilheteEstacionamento>(b =>
        {
            b.Property(x => x.DataEmissao);
            b.Property(x => x.Codigo).HasMaxLength(8);
            b.HasIndex(x => x.Codigo).IsUnique();
        });

        model.Entity<Estacionamento>(e =>
        {
            e.Property(x => x.DataHoraEntrada);
            e.Property(x => x.DataHoraSaida);
            e.Property(x => x.TarifaHoraAplicada);
            e.Property(x => x.ValorDevido);
            e.Property(x => x.BilheteApresentadoNaSaida);
            e.Property(x => x.Estado).HasConversion<string>().HasMaxLength(20);

            e.HasOne(x => x.Veiculo).WithMany().HasForeignKey("VeiculoId").IsRequired().OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Lugar).WithMany().HasForeignKey("LugarId").IsRequired().OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Tarifario).WithMany().HasForeignKey("TarifarioId").IsRequired().OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Bilhete).WithOne().HasForeignKey<BilheteEstacionamento>("EstacionamentoId").IsRequired();
            e.HasOne(x => x.Pagamento).WithOne().HasForeignKey<Pagamento>("EstacionamentoId").IsRequired();

            // Uma única sessão em aberto por veículo e por lugar
            // MySQL não tem índices filtrados: a coluna gerada fica NULL quando a sessão termina,
            // e um índice único aceita vários NULL
            e.Property<int?>("VeiculoEmAberto")
                .HasComputedColumnSql("CASE WHEN `Estado` <> 'Concluido' THEN `VeiculoId` END", stored: false);
            e.Property<int?>("LugarEmAberto")
                .HasComputedColumnSql("CASE WHEN `Estado` <> 'Concluido' THEN `LugarId` END", stored: false);
            e.HasIndex("VeiculoEmAberto").IsUnique();
            e.HasIndex("LugarEmAberto").IsUnique();
        });

        model.Entity<Pagamento>(p =>
        {
            p.Property(x => x.Valor);
            p.Property(x => x.DataHora);
            p.Property(x => x.Metodo);
            p.Property(x => x.Estado);
        });

        model.Entity<Tarifario>(t =>
        {
            t.Property(x => x.TarifaCarroHora);
            t.Property(x => x.TarifaMotocicloHora);
            t.Property(x => x.DataInicioVigencia);
        });

        // Dados iniciais (valores de exemplo)
        model.Entity<Piso>().HasData(
            new { Id = 1, Numero = 1, Capacidade = 20 },
            new { Id = 2, Numero = 2, Capacidade = 20 },
            new { Id = 3, Numero = 3, Capacidade = 20 });

        // Lugares de exemplo
        model.Entity<LugarNormal>().HasData(
            new { Id = 1, Codigo = "P1-N001", Estado = EstadoLugar.Livre, Activo = true, PisoId = 1 },
            new { Id = 2, Codigo = "P1-N002", Estado = EstadoLugar.Livre, Activo = true, PisoId = 1 });
        model.Entity<LugarDeficiente>().HasData(
            new { Id = 3, Codigo = "P1-D001", Estado = EstadoLugar.Livre, Activo = true, PisoId = 1 });
        model.Entity<LugarMota>().HasData(
            new { Id = 4, Codigo = "P1-M001", Estado = EstadoLugar.Livre, Activo = true, PisoId = 1 });

        model.Entity<Tarifario>().HasData(new
        {
            Id = 1, TarifaCarroHora = 500m, TarifaMotocicloHora = 250m,
            DataInicioVigencia = new DateTime(2026, 1, 1)
        });
    }
}
