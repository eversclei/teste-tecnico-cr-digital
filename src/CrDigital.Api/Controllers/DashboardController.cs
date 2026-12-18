using System.ComponentModel;
using CrDigital.Api.Dados.Interfaces;
using CrDigital.Api.Dominio;
using CrDigital.Api.Infra;
using CrDigital.Api.Models.Respostas;
using CrDigital.Api.Montagem;
using Microsoft.AspNetCore.Mvc;

namespace CrDigital.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Tags("Dashboard")]
[ProducesResponseType<ErroResposta>(StatusCodes.Status400BadRequest)]
public sealed class DashboardController(IDashboardRepositorio repositorio, MetricasRequisicao metricas) : ControllerBase
{
    [HttpGet("{plantaId?}")]
    [EndpointSummary("Snapshots e KPIs mais recentes de uma planta")]
    [ProducesResponseType<DashboardResposta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErroResposta>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DashboardResposta>> Obter(
        [Description("Identificador da planta")] string? plantaId,
        [Description("Quantidade de dias com snapshot, de 1 a 30 (padrão 10)")] string? dias,
        CancellationToken ct)
    {
        if (!Filtros.TentarId(plantaId, out int id))
        {
            return BadRequest(new ErroResposta("ID de planta inválido"));
        }

        var dados = await repositorio.ObterAsync(id, Filtros.InterpretarDias(dias), ct);
        if (dados is null)
        {
            return NotFound(new ErroResposta("Planta não encontrada"));
        }

        var snapshots = Montador.Snapshots(dados);
        return new DashboardResposta(
            new PlantaResposta(dados.Planta.Id, dados.Planta.Nome, dados.Planta.Codigo),
            metricas.TempoMs, metricas.ConsultasSql, snapshots);
    }
}
