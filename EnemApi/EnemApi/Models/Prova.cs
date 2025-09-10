namespace EnemApi.Models;

public class Prova
{
    public int Id { get; set; }
    public int AlunoId { get; set; }
    public int LocalProvaId { get; set; }
    public double NotaRedacao { get; set; }
    public double NotaMatematica { get; set; }
    public double NotaCienciasNatureza { get; set; }
    public double NotaCienciasHumanas { get; set; }
    public double NotaLinguagens { get; set; }
}
