namespace CrDigital.Api.Models.Respostas;

public sealed record ListaResposta<T>(int Total, long TempoMs, int ConsultasSql, IReadOnlyList<T> Itens);
