using CrDigital.Api.Models.Banco;

namespace CrDigital.Api.Dados.Interfaces;

public interface IDashboardRepositorio
{
    Task<DashboardDados?> ObterAsync(int plantaId, int dias, CancellationToken ct);
}
