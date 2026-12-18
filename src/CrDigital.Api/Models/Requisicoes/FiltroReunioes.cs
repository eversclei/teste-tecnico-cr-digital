using CrDigital.Api.Dominio;

namespace CrDigital.Api.Models.Requisicoes;

public sealed record FiltroReunioes(int? PlantaId, string? Nivel, Turno? Turno);
