namespace CrDigital.Api.Models.Banco;

public sealed record DashboardDados(
    PlantaLinha Planta, IReadOnlyList<SnapshotLinha> Snapshots, IReadOnlyList<MedicaoLinha> Medicoes);
