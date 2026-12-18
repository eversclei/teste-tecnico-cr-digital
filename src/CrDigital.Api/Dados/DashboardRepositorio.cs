using CrDigital.Api.Dados.Interfaces;
using CrDigital.Api.Infra;
using CrDigital.Api.Models.Banco;
using Dapper;
using Npgsql;

namespace CrDigital.Api.Dados;

public sealed class DashboardRepositorio(NpgsqlDataSource fonte, MetricasRequisicao metricas) : IDashboardRepositorio
{
    internal const string Dashboard = """
        SELECT id, nome, codigo FROM planta WHERE id = @plantaId;

        SELECT DISTINCT ON (s.periodo)
               s.id, s.planta_id, to_char(s.periodo, 'YYYY-MM-DD') AS periodo,
               COALESCE(s.delay, 0) AS delay, COALESCE(s.speed_loss, 0) AS speed_loss,
               COALESCE(s.waste, 0) AS waste, COALESCE(s.oee, 0) AS oee,
               s.kpi_json ->> 'tendencia' AS tendencia, s.kpi_json ->> 'trend' AS trend,
               COALESCE(s.recalculado, FALSE) AS recalculado
        FROM dashboard_snapshot s
        WHERE s.planta_id = @plantaId AND s.periodo IS NOT NULL
        ORDER BY s.periodo DESC, s.id DESC
        LIMIT @dias;

        WITH dias AS (
            SELECT DISTINCT periodo FROM dashboard_snapshot
            WHERE planta_id = @plantaId AND periodo IS NOT NULL
            ORDER BY periodo DESC
            LIMIT @dias)
        SELECT v.id, i.id AS indicador_id, i.nome, i.unidade,
               to_char(d.periodo, 'YYYY-MM-DD') AS periodo,
               COALESCE(v.real, 0) AS real, COALESCE(v.acumulado, 0) AS acumulado,
               v.override_valor, v.origem,
               COALESCE(i.limite_verde, 0) AS limite_verde, COALESCE(i.limite_amarelo, 0) AS limite_amarelo,
               COALESCE(i.meta, 0) AS meta_padrao, m.valor AS meta_valor, m.tipo_periodo AS meta_tipo_periodo
        FROM dias d
        CROSS JOIN indicador i
        CROSS JOIN LATERAL (
            SELECT iv.id, iv.real, iv.acumulado, iv.override_valor, iv.origem
            FROM indicador_valor iv
            WHERE iv.planta_id = @plantaId AND iv.periodo = d.periodo AND iv.indicador_id = i.id
            ORDER BY iv.id DESC
            LIMIT 1) v
        LEFT JOIN LATERAL (
            SELECT mi.valor, mi.tipo_periodo
            FROM meta_indicador mi
            WHERE mi.planta_id = @plantaId AND mi.periodo = d.periodo AND mi.indicador_id = i.id
            ORDER BY (mi.tipo_periodo IS NOT DISTINCT FROM 'DIA') DESC, mi.id DESC
            LIMIT 1) m ON TRUE
        ORDER BY d.periodo DESC, i.id;
        """;

    internal const int SelectsDoDashboard = 3;

    public async Task<DashboardDados?> ObterAsync(int plantaId, int dias, CancellationToken ct)
    {
        await using var conexao = await fonte.OpenConnectionAsync(ct);
        metricas.RegistrarConsultas(SelectsDoDashboard);

        await using var lote = await conexao.QueryMultipleAsync(
            new CommandDefinition(Dashboard, new { plantaId, dias }, cancellationToken: ct));

        var planta = await lote.ReadSingleOrDefaultAsync<PlantaLinha>();
        if (planta is null)
        {
            return null;
        }

        return new DashboardDados(
            Planta: planta,
            Snapshots: await lote.LerListaAsync<SnapshotLinha>(),
            Medicoes: await lote.LerListaAsync<MedicaoLinha>());
    }
}
