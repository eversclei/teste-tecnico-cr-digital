namespace CrDigital.Api.Models.Respostas;

public sealed record ResumoPlano(
    long Id, PessoaResposta? Dono, string Descricao, string Prazo, string Status, string Semaforo,
    bool Concluido, IReadOnlyList<ResumoPlanoComentario> Comentarios);
