namespace CrDigital.Api.Models.Banco;

public sealed record PlantaLinha
{
    public int Id { get; init; }
    public string Nome { get; init; } = "";
    public string Codigo { get; init; } = "";
}
