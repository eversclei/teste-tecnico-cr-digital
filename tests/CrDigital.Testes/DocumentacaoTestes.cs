using System.Net;
using System.Text.Json;

namespace CrDigital.Testes;

public class DocumentacaoTestes
{
    [Fact]
    public async Task Swagger_documenta_as_rotas_da_api()
    {
        using var fabrica = new FabricaApi();
        using var cliente = fabrica.CreateClient();

        using var pagina = await cliente.GetAsync("/swagger/index.html");
        var documento = JsonDocument.Parse(await cliente.GetStringAsync("/openapi/v1.json")).RootElement;

        Assert.Equal(HttpStatusCode.OK, pagina.StatusCode);
        Assert.Equal(
            ["/api/dashboard/{plantaId}", "/api/escalonamentos", "/api/piaps", "/api/reunioes",
             "/api/reunioes/{id}/resumo", "/health"],
            documento.GetProperty("paths").EnumerateObject().Select(p => p.Name).Order());
    }

    [Fact]
    public async Task Swagger_nao_e_exposto_em_producao()
    {
        using var fabrica = new FabricaApi("Production");
        using var cliente = fabrica.CreateClient();

        using var pagina = await cliente.GetAsync("/swagger/index.html");
        using var documento = await cliente.GetAsync("/openapi/v1.json");

        Assert.Equal(HttpStatusCode.NotFound, pagina.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, documento.StatusCode);
    }
}
