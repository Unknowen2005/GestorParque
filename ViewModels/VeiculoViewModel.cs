using System.ComponentModel.DataAnnotations;

namespace GestaoParque.ViewModels;

public class VeiculoViewModel
{
    [Required] public string Tipo { get; set; } = "Carro";
    [Required(ErrorMessage = "Indique a matrícula."), StringLength(20)] public string Matricula { get; set; } = "";
    [Required(ErrorMessage = "Indique a marca.")] public string Marca { get; set; } = "";
    [Required(ErrorMessage = "Indique o modelo.")] public string Modelo { get; set; } = "";
    [Required(ErrorMessage = "Indique a cor.")] public string Cor { get; set; } = "";
    public bool TemAutorizacaoEspecial { get; set; }
    public bool VoltarParaEntrada { get; set; }
}
