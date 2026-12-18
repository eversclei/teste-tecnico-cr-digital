namespace CrDigital.Api.Models.Respostas;

public sealed record ResumoPiap(
    long Id, int CriadoPorId, string? Problema, string? Impacto, string? AcaoImediata, bool Top3,
    bool GoAndSee, bool SuporteSolicitado, string? Status, string CriadoEm,
    IReadOnlyList<ResumoEscalonamento> Escalonamentos);
