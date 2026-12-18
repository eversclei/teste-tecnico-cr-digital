namespace CrDigital.Api.Models.Banco;

public sealed record PilarLinha
{
    public int PilarId { get; init; }
    public string? Descricao { get; init; }
    public int Ordem { get; init; }
    public int TimerSegundos { get; init; }
    public string Observacao { get; init; } = "";
}
