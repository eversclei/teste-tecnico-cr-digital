namespace CrDigital.Api.Models.Banco;

public sealed record PlanoLinha
{
    public long Id { get; init; }
    public int? DonoId { get; init; }
    public string? DonoNome { get; init; }
    public string? DonoCargo { get; init; }
    public string Descricao { get; init; } = "";
    public string Prazo { get; init; } = "";
    public string Status { get; init; } = "";
    public string Semaforo { get; init; } = "";
    public bool Concluido { get; init; }
}
