namespace CrDigital.Api.Models.Banco;

public sealed record ReuniaoLinha
{
    public long Id { get; init; }
    public int PlantaId { get; init; }
    public string? PlantaNome { get; init; }
    public string? PlantaCodigo { get; init; }
    public string? Nivel { get; init; }
    public string DataReuniao { get; init; } = "";
    public string DiaSemana { get; init; } = "";
    public string Inicio { get; init; } = "";
    public string Fim { get; init; } = "";
    public string? Status { get; init; }
    public int CampoTimerSegundos { get; init; }
    public string ResumoTexto { get; init; } = "";
    public int TotalParticipantes { get; init; }
    public int TotalPresentes { get; init; }
    public int TotalPiaps { get; init; }
    public int TotalPlanosAbertos { get; init; }
}
