using Microsoft.OpenApi;

namespace CrDigital.Api.Infra;

public static class Documentacao
{
    public static void AdicionarDocumentacao(this IServiceCollection servicos) =>
        servicos.AddOpenApi(opcoes => opcoes.AddDocumentTransformer((documento, _, _) =>
        {
            documento.Info = new OpenApiInfo { Title = "CR Digital", Version = "v1" };
            return Task.CompletedTask;
        }));

    public static void MapearDocumentacao(this WebApplication app)
    {
        app.MapOpenApi();
        app.UseSwaggerUI(opcoes =>
        {
            opcoes.SwaggerEndpoint("/openapi/v1.json", "CR Digital v1");
            opcoes.DocumentTitle = "CR Digital";
        });
    }
}
