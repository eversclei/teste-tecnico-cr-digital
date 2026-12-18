namespace CrDigital.Api.Models.Banco;

public sealed record ComentarioLinha
{
    public long Id { get; init; }
    public long EntidadeId { get; init; }
    public string? Autor { get; init; }
    public string? Texto { get; init; }
    public string CriadoEm { get; init; } = "";
}
