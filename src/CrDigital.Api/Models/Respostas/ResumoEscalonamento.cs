namespace CrDigital.Api.Models.Respostas;

public sealed record ResumoEscalonamento(
    long Id, string NivelOrigem, string NivelDestino, long? CampoEscalonadoId, string Motivo);
