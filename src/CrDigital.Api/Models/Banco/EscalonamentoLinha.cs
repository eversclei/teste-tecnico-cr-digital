namespace CrDigital.Api.Models.Banco;

public sealed record EscalonamentoLinha
{
    public long Id { get; init; }
    public long PiapId { get; init; }
    public string NivelOrigem { get; init; } = "";
    public string NivelDestino { get; init; } = "";
    public long? CampoEscalonadoId { get; init; }
    public string Motivo { get; init; } = "";
    public string CriadoEm { get; init; } = "";
    public long? AnteriorId { get; init; }
    public string? AnteriorNivelOrigem { get; init; }
    public string? AnteriorNivelDestino { get; init; }
    public long? ResumoPiapId { get; init; }
    public string? PiapProblema { get; init; }
    public string? PiapStatus { get; init; }
    public int PiapPlantaId { get; init; }
}
