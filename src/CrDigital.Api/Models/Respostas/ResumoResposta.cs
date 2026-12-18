namespace CrDigital.Api.Models.Respostas;

public sealed record ResumoResposta(
    long TempoMs, int ConsultasSql, ResumoReuniao Reuniao, int TempoTotalPilaresSegundos,
    IReadOnlyList<ResumoParticipante> Participantes, IReadOnlyList<ResumoPilar> Pilares,
    IReadOnlyList<ResumoIndicador> Indicadores, IReadOnlyList<ResumoPlano> PlanosAcao,
    IReadOnlyList<ResumoPiap> Piaps, IReadOnlyList<ComentarioResposta> Comentarios);
