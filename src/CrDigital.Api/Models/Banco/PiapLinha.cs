namespace CrDigital.Api.Models.Banco;

public sealed record PiapLinha
{
    public long Id { get; init; }
    public int PlantaId { get; init; }
    public long ReuniaoId { get; init; }
    public int? AutorId { get; init; }
    public string? AutorNome { get; init; }
    public string? AutorCargo { get; init; }
    public int CriadoPorId { get; init; }
    public string? Problema { get; init; }
    public string? Impacto { get; init; }
    public string? AcaoImediata { get; init; }
    public bool Top3 { get; init; }
    public bool GoAndSee { get; init; }
    public bool SuporteSolicitado { get; init; }
    public string? Status { get; init; }
    public string CriadoEm { get; init; } = "";
}
