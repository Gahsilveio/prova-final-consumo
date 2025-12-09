namespace API.Models;
public class RegistroConsumoAgua
{
    public int Id { get; set; }
    public string? Nome { get; set; }
    public double Peso { get; set; }
    public double ConsumoIdeal { get; set; }
    public string? Classificacao { get; set; }
    public DateTime CriadoEm { get; set; }
}