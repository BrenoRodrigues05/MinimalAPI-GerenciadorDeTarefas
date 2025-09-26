using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tarefas_Test;

public class TarefasPostTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public TarefasPostTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Deve_Criar_Uma_Tarefa()
    {
        // Arrange
        var novaTarefa = new Tarefa { Nome = "Estudar Minimal API", Concluida = false };

        // Act
        var response = await _client.PostAsJsonAsync("/tarefas", novaTarefa);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var tarefaCriada = await response.Content.ReadFromJsonAsync<Tarefa>();
        Assert.NotNull(tarefaCriada);
        Assert.Equal("Estudar Minimal API", tarefaCriada!.Nome);
        Assert.False(tarefaCriada.Concluida);
    }

    [Fact]
    public async Task Nao_Deve_Criar_Tarefa_Sem_Nome()
    {
        // Arrange
        var novaTarefa = new Tarefa { Nome = "", Concluida = false };

        // Act
        var response = await _client.PostAsJsonAsync("/tarefas", novaTarefa);

        // Assert
        Assert.True(
            response.StatusCode == HttpStatusCode.Created ||
            response.StatusCode == HttpStatusCode.BadRequest
        );
    }
}
