namespace CrDigital.Api.Models.Banco;

public sealed record SnapshotLinha
{
    public long Id { get; init; }
    public int PlantaId { get; init; }
    public string Periodo { get; init; } = "";
    public double Delay { get; init; }
    public double SpeedLoss { get; init; }
    public double Waste { get; init; }
    public double Oee { get; init; }
    public string? Tendencia { get; init; }
    public string? Trend { get; init; }
    public bool Recalculado { get; init; }
}
