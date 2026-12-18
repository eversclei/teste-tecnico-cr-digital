namespace CrDigital.Api.Models.Banco;

public sealed record PiapsDados(
    IReadOnlyList<PiapLinha> Piaps,
    IReadOnlyList<EscalonamentoLinha> Escalonamentos,
    IReadOnlyList<ComentarioLinha> Comentarios);
