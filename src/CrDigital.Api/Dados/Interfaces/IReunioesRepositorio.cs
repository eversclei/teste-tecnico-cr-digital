using CrDigital.Api.Models.Banco;
using CrDigital.Api.Models.Requisicoes;

namespace CrDigital.Api.Dados.Interfaces;

public interface IReunioesRepositorio
{
    Task<IReadOnlyList<ReuniaoLinha>> ListarAsync(FiltroReunioes filtro, CancellationToken ct);

    Task<ResumoDados?> ObterResumoAsync(long id, CancellationToken ct);
}
