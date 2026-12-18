namespace CrDigital.Api.Models.Respostas;

public sealed record EscalonamentoItem(
    long Id, long PiapId, string NivelOrigem, string NivelDestino, long? CampoEscalonadoId,
    EscalonamentoAnterior? EscalonamentoAnterior, string Motivo, string CriadoEm, PiapResumo? PiapResumo);
