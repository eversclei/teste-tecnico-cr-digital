using CrDigital.Api.Dados.Interfaces;
using CrDigital.Api.Models.Banco;
using CrDigital.Api.Models.Requisicoes;

namespace CrDigital.Testes;

public sealed class BancoSimulado
    : IReunioesRepositorio, IDashboardRepositorio, IOcorrenciasRepositorio, IVerificadorBanco
{
    public Exception? Falha { get; set; }
    public IReadOnlyList<ReuniaoLinha> Reunioes { get; set; } = [];
    public ResumoDados? Resumo { get; set; }
    public DashboardDados? Dashboard { get; set; }
    public PiapsDados Piaps { get; set; } = new([], [], []);
    public IReadOnlyList<EscalonamentoLinha> Escalonamentos { get; set; } = [];

    public FiltroReunioes? FiltroReunioes { get; private set; }
    public FiltroPiaps? FiltroPiaps { get; private set; }
    public FiltroEscalonamentos? FiltroEscalonamentos { get; private set; }
    public int Dias { get; private set; }

    public Task<IReadOnlyList<ReuniaoLinha>> ListarAsync(FiltroReunioes filtro, CancellationToken ct)
    {
        FiltroReunioes = filtro;
        return Responder(Reunioes);
    }

    public Task<ResumoDados?> ObterResumoAsync(long id, CancellationToken ct) => Responder(Resumo);

    public Task<DashboardDados?> ObterAsync(int plantaId, int dias, CancellationToken ct)
    {
        Dias = dias;
        return Responder(Dashboard);
    }

    public Task<PiapsDados> ListarPiapsAsync(FiltroPiaps filtro, CancellationToken ct)
    {
        FiltroPiaps = filtro;
        return Responder(Piaps);
    }

    public Task<IReadOnlyList<EscalonamentoLinha>> ListarEscalonamentosAsync(
        FiltroEscalonamentos filtro, CancellationToken ct)
    {
        FiltroEscalonamentos = filtro;
        return Responder(Escalonamentos);
    }

    public Task VerificarAsync(CancellationToken ct) => Responder(true);

    private Task<T> Responder<T>(T valor) =>
        Falha is null ? Task.FromResult(valor) : Task.FromException<T>(Falha);
}
