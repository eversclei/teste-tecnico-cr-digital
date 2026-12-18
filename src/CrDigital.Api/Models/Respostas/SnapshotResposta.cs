namespace CrDigital.Api.Models.Respostas;

public sealed record SnapshotResposta(
    long Id, int PlantaId, string Periodo, double Delay, double SpeedLoss, double Waste, double Oee,
    string Tendencia, bool Recalculado, IReadOnlyList<KpiResposta> Kpis);
