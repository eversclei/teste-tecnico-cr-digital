namespace CrDigital.Api.Models.Banco;

public sealed record MedicaoLinha
{
    public long Id { get; init; }
    public int IndicadorId { get; init; }
    public string? Nome { get; init; }
    public string? Unidade { get; init; }
    public string Periodo { get; init; } = "";
    public double Real { get; init; }
    public double Acumulado { get; init; }
    public string? OverrideValor { get; init; }
    public string? Origem { get; init; }
    public double LimiteVerde { get; init; }
    public double LimiteAmarelo { get; init; }
    public double MetaPadrao { get; init; }
    public string? MetaValor { get; init; }
    public string? MetaTipoPeriodo { get; init; }
}
