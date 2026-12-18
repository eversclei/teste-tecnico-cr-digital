namespace CrDigital.Api.Models.Respostas;

public sealed record PiapItem(
    long Id, int PlantaId, long ReuniaoId, PessoaResposta? CriadoPor, string Problema, string Impacto,
    string AcaoImediata, bool Top3, bool GoAndSee, bool SuporteSolicitado, string Status, string CriadoEm,
    IReadOnlyList<PiapEscalonamento> Escalonamentos, IReadOnlyList<ComentarioResposta> Comentarios);
