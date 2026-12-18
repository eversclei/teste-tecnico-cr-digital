namespace CrDigital.Api.Models.Respostas;

public sealed record PiapEscalonamento(
    long Id, string NivelOrigem, string NivelDestino, long? CampoEscalonadoId, string Motivo, string CriadoEm);
