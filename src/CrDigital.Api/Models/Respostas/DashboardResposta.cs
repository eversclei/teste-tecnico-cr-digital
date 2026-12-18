namespace CrDigital.Api.Models.Respostas;

public sealed record DashboardResposta(
    PlantaResposta Planta, long TempoMs, int ConsultasSql, IReadOnlyList<SnapshotResposta> Snapshots);
