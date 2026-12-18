using System.ComponentModel;
using CrDigital.Api.Dados.Interfaces;
using CrDigital.Api.Dominio;
using CrDigital.Api.Infra;
using CrDigital.Api.Models.Respostas;
using CrDigital.Api.Montagem;
using Microsoft.AspNetCore.Mvc;

namespace CrDigital.Api.Controllers;

[ApiController]
[Route("api/escalonamentos")]
[Tags("Ocorrências")]
[ProducesResponseType<ErroResposta>(StatusCodes.Status400BadRequest)]
public sealed class EscalonamentosController(IOcorrenciasRepositorio repositorio, MetricasRequisicao metricas)
    : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Trilha de escalonamentos entre níveis")]
    [ProducesResponseType<ListaResposta<EscalonamentoItem>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ListaResposta<EscalonamentoItem>>> Listar(
        [Description("Nível de origem: N1 a N5")] string? nivelOrigem,
        [Description("Nível de destino: N1 a N5")] string? nivelDestino,
        CancellationToken ct)
    {
        if (!Filtros.TentarEscalonamentos(nivelOrigem, nivelDestino, out var filtro, out var erro))
        {
            return BadRequest(erro);
        }

        var linhas = await repositorio.ListarEscalonamentosAsync(filtro, ct);
        var itens = linhas.Select(Montador.Escalonamento).ToList();
        return new ListaResposta<EscalonamentoItem>(itens.Count, metricas.TempoMs, metricas.ConsultasSql, itens);
    }
}
