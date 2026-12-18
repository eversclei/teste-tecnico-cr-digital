namespace CrDigital.Api.Models.Respostas;

public sealed record ResumoParticipante(
    int PessoaId, string Nome, string? Email, string? Cargo, bool Presente, string Papel);
