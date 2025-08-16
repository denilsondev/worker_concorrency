namespace WorkerConcorrency.Models;

public class DadoProcessamento
{
    public int Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public StatusProcessamento Status { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime? DataProcessamento { get; set; }
}
