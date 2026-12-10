using System.ComponentModel.DataAnnotations;

namespace ExoApi.Models;

public class Projeto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O campo Nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O campo Nome deve ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "O campo Descricao deve ter no máximo 500 caracteres.")]
    public string? Descricao { get; set; }

    [Required(ErrorMessage = "O campo DataInicio é obrigatório.")]
    public DateTime DataInicio { get; set; }

    [Required(ErrorMessage = "O campo DataFim é obrigatório.")]
    public DateTime DataFim { get; set; }

    public bool Ativo { get; set; } = true;
}
