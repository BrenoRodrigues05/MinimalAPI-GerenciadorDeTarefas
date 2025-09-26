using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tarefas_Test;

public class TarefasGetTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public TarefasGetTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Deve_Listar_Tarefas()
    {
        // Act
        var response = await _client.GetAsync("/tarefas");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var tarefas = await response.Content.ReadFromJsonAsync<List<Tarefa>>();
        Assert.NotNull(tarefas);
    }

    [Fact]
    public async Task Deve_Retornar_NotFound_Quando_Tarefa_Nao_Existir()
    {
        // Act
        var response = await _client.GetAsync("/tarefas/999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
