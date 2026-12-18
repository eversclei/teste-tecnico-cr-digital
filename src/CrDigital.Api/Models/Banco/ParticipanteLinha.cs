namespace CrDigital.Api.Models.Banco;

public sealed record ParticipanteLinha
{
    public int PessoaId { get; init; }
    public string? Nome { get; init; }
    public string? Email { get; init; }
    public string? Cargo { get; init; }
    public bool Presente { get; init; }
    public string? Papel { get; init; }
}
