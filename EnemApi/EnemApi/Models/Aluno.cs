using System.ComponentModel.DataAnnotations;

namespace EnemApi.Models;

public class Aluno
{
    public int Id { get; set; }
    [Required(ErrorMessage ="O nome é obrigatório")]
    public string Nome { get; set; }
    [Required(ErrorMessage = "O CPF é obrigatório")]
    public string CPF { get; set; }
    public DateTime DataNascimento { get; set; }
}
