using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using CrDigital.Api.Dados;
using CrDigital.Api.Dados.Interfaces;
using CrDigital.Api.Infra;
using CrDigital.Api.Models.Respostas;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

[assembly: InternalsVisibleTo("CrDigital.Testes")]

var builder = WebApplication.CreateBuilder(args);

var porta = builder.Configuration["PORT"];
if (!string.IsNullOrWhiteSpace(porta))
{
    builder.WebHost.UseUrls($"http://localhost:{porta.Trim()}");
}
else if (string.IsNullOrWhiteSpace(builder.Configuration["URLS"]))
{
    builder.WebHost.UseUrls("http://localhost:3400");
}

Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

builder.Services.ConfigureHttpJsonOptions(opcoes => ConfigurarJson(opcoes.SerializerOptions));
builder.Services
    .AddControllers(opcoes => opcoes.Filters.Add(new ProducesAttribute("application/json")))
    .AddJsonOptions(opcoes => ConfigurarJson(opcoes.JsonSerializerOptions))
    .ConfigureApiBehaviorOptions(opcoes =>
    {
        opcoes.SuppressMapClientErrors = true;
        opcoes.InvalidModelStateResponseFactory = _ =>
            new BadRequestObjectResult(new ErroResposta("Requisição inválida"));
    });
builder.Services.AddExceptionHandler<TratadorDeExcecoes>();

builder.Services.AddSingleton(sp =>
    new NpgsqlDataSourceBuilder(ConfiguracaoBanco.MontarConexao(sp.GetRequiredService<IConfiguration>())).Build());
builder.Services.AddScoped<MetricasRequisicao>();
builder.Services.AddScoped<IReunioesRepositorio, ReunioesRepositorio>();
builder.Services.AddScoped<IDashboardRepositorio, DashboardRepositorio>();
builder.Services.AddScoped<IOcorrenciasRepositorio, OcorrenciasRepositorio>();
builder.Services.AddScoped<IVerificadorBanco, VerificadorBanco>();

builder.Services.AdicionarDocumentacao();

var app = builder.Build();

app.Use((contexto, proximo) =>
{
    contexto.Response.OnStarting(() =>
    {
        contexto.Response.Headers.XContentTypeOptions = "nosniff";
        return Task.CompletedTask;
    });
    return proximo(contexto);
});
app.UseExceptionHandler(_ => { });
app.UseStatusCodePages(contexto =>
{
    var http = contexto.HttpContext;
    var erro = http.Response.StatusCode switch
    {
        StatusCodes.Status404NotFound =>
            new ErroResposta("Rota não encontrada") { Caminho = http.Request.Path },
        StatusCodes.Status405MethodNotAllowed =>
            new ErroResposta("Método não permitido") { MetodoRecebido = http.Request.Method },
        _ => new ErroResposta("Requisição inválida")
    };
    return http.Response.WriteAsJsonAsync(erro);
});
if (app.Environment.IsDevelopment())
{
    app.MapearDocumentacao();
}

app.MapControllers();

app.Run();

static void ConfigurarJson(JsonSerializerOptions opcoes)
{
    opcoes.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
    opcoes.NumberHandling = JsonNumberHandling.Strict;
}
