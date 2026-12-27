using GestaoParque.Application;
using GestaoParque.Domain.Interfaces;
using GestaoParque.Infrastructure;
using GestaoParque.Infrastructure.Repositorios;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
var ligacao = builder.Configuration.GetConnectionString("Parque")!;
builder.Services.AddDbContext<ParqueDbContext>(o =>
    o.UseMySQL(ligacao));
builder.Services.AddScoped<IVeiculoRepositorio, VeiculoRepositorio>();
builder.Services.AddScoped<ILugarRepositorio, LugarRepositorio>();
builder.Services.AddScoped<IEstacionamentoRepositorio, EstacionamentoRepositorio>();
builder.Services.AddScoped<ITarifarioRepositorio, TarifarioRepositorio>();

builder.Services.AddScoped<EstacionamentoServico>();
builder.Services.AddScoped<PagamentoServico>();
builder.Services.AddScoped<LugarServico>();
builder.Services.AddScoped<TarifarioServico>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();
