using GestaoParque.Domain;
using GestaoParque.Domain.Entidades;
using GestaoParque.Domain.Enumeracoes;
using GestaoParque.Domain.Interfaces;

namespace GestaoParque.Application;

public enum TipoLugar { Normal, Deficiente, Mota }

public class LugarServico
{
    private readonly ILugarRepositorio _lugares;
    public LugarServico(ILugarRepositorio lugares) => _lugares = lugares;

    public ParqueEstacionamento ObterParque() => new(_lugares.ObterPisos());

    public string GerarCodigo(int numeroPiso, TipoLugar tipo)
    {
        var letra = tipo switch { TipoLugar.Normal => "N", TipoLugar.Deficiente => "D", _ => "M" };
        var prefixo = $"P{numeroPiso}-{letra}";

        var ultimo = ObterParque().Pisos.SelectMany(p => p.Lugares)
            .Where(l => l.Codigo.StartsWith(prefixo))
            .Select(l => int.TryParse(l.Codigo[prefixo.Length..], out var n) ? n : 0)
            .DefaultIfEmpty(0)
            .Max();

        return $"{prefixo}{ultimo + 1:D3}";
    }

    public void Adicionar(int numeroPiso, TipoLugar tipo, string codigo)
    {
        ValidarCodigo(codigo);
        Lugar lugar = tipo switch
        {
            TipoLugar.Normal => new LugarNormal(codigo),
            TipoLugar.Deficiente => new LugarDeficiente(codigo),
            TipoLugar.Mota => new LugarMota(codigo),
            _ => throw new ArgumentException("Tipo de lugar inválido.")
        };
        ObterPiso(ObterParque(), numeroPiso).AdicionarLugar(lugar);
        _lugares.Guardar();
    }

    public void EditarCodigo(int lugarId, string novoCodigo)
    {
        var (_, lugar) = ObterLugar(lugarId);
        if (!lugar.Codigo.Equals(novoCodigo.Trim(), StringComparison.OrdinalIgnoreCase))
            ValidarCodigo(novoCodigo);
        lugar.AlterarCodigo(novoCodigo);
        _lugares.Guardar();
    }

    public void Remover(int lugarId)
    {
        var (piso, lugar) = ObterLugar(lugarId);
        piso.RemoverLugar(lugar);
        _lugares.Guardar();
    }

    public void AlterarCapacidade(int numeroPiso, int capacidade)
    {
        ObterPiso(ObterParque(), numeroPiso).AlterarCapacidade(capacidade);
        _lugares.Guardar();
    }

    private void ValidarCodigo(string codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo)) throw new ArgumentException("O código é obrigatório.");
        if (_lugares.CodigoExiste(codigo)) throw new InvalidOperationException("O código já existe.");
    }

    private static Piso ObterPiso(ParqueEstacionamento parque, int numero) =>
        parque.Pisos.FirstOrDefault(p => p.Numero == numero)
        ?? throw new InvalidOperationException("Piso inexistente.");

    private (Piso, Lugar) ObterLugar(int id)
    {
        foreach (var piso in ObterParque().Pisos)
        {
            var lugar = piso.Lugares.FirstOrDefault(l => l.Id == id && l.Activo);
            if (lugar is not null) return (piso, lugar);
        }
        throw new InvalidOperationException("Lugar inexistente.");
    }
}
