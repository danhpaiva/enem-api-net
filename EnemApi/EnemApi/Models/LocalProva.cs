using System.ComponentModel.DataAnnotations;

namespace EnemApi.Models;

public class LocalProva
{
    public int Id { get; set; }
    [Required(ErrorMessage ="O NOME do local é obrigatório.")]
    public string Nome { get; set; }
    [Required(ErrorMessage = "O Endereco do local é obrigatório.")]
    public string Endereco { get; set; }
    public int Capacidade { get; set; }
}
