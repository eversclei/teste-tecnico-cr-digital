using CrDigital.Api.Models.Banco;
using CrDigital.Api.Models.Requisicoes;

namespace CrDigital.Api.Dados.Interfaces;

public interface IOcorrenciasRepositorio
{
    Task<PiapsDados> ListarPiapsAsync(FiltroPiaps filtro, CancellationToken ct);

    Task<IReadOnlyList<EscalonamentoLinha>> ListarEscalonamentosAsync(
        FiltroEscalonamentos filtro, CancellationToken ct);
}
