namespace CrDigital.Api.Models.Banco;

public sealed record ResumoDados(
    ReuniaoLinha Reuniao,
    IReadOnlyList<ParticipanteLinha> Participantes,
    IReadOnlyList<PilarLinha> Pilares,
    IReadOnlyList<MedicaoLinha> Medicoes,
    IReadOnlyList<PlanoLinha> Planos,
    IReadOnlyList<ComentarioLinha> ComentariosPlanos,
    IReadOnlyList<PiapLinha> Piaps,
    IReadOnlyList<EscalonamentoLinha> Escalonamentos,
    IReadOnlyList<ComentarioLinha> Comentarios);
