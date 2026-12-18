using System.ComponentModel;
using CrDigital.Api.Dados.Interfaces;
using CrDigital.Api.Dominio;
using CrDigital.Api.Infra;
using CrDigital.Api.Models.Respostas;
using CrDigital.Api.Montagem;
using Microsoft.AspNetCore.Mvc;

namespace CrDigital.Api.Controllers;

[ApiController]
[Route("api/piaps")]
[Tags("Ocorrências")]
[ProducesResponseType<ErroResposta>(StatusCodes.Status400BadRequest)]
public sealed class PiapsController(IOcorrenciasRepositorio repositorio, MetricasRequisicao metricas) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Lista anomalias com autor, escalonamentos e comentários recentes")]
    [ProducesResponseType<ListaResposta<PiapItem>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ListaResposta<PiapItem>>> Listar(
        [Description("Status, por exemplo ABERTO, EM_ANALISE, EM_TRATATIVA ou CONCLUIDO")] string? status,
        [Description("true para só os três mais críticos, false para os demais")] string? top3,
        CancellationToken ct)
    {
        if (!Filtros.TentarPiaps(status, top3, out var filtro, out var erro))
        {
            return BadRequest(erro);
        }

        var dados = await repositorio.ListarPiapsAsync(filtro, ct);
        var itens = Montador.Piaps(dados);
        return new ListaResposta<PiapItem>(itens.Count, metricas.TempoMs, metricas.ConsultasSql, itens);
    }
}
