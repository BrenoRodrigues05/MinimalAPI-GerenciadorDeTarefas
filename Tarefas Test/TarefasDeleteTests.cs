using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tarefas_Test;

public class TarefasDeleteTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public TarefasDeleteTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Deve_Deletar_Tarefa()
    {
        // Arrange: cria uma tarefa primeiro
        var tarefa = new Tarefa { Nome = "Aprender DELETE", Concluida = false };
        var createResponse = await _client.PostAsJsonAsync("/tarefas", tarefa);
        var tarefaCriada = await createResponse.Content.ReadFromJsonAsync<Tarefa>();

        // Act: deleta a tarefa
        var deleteResponse = await _client.DeleteAsync($"/tarefas/{tarefaCriada!.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        // Verifica se realmente foi deletada
        var getResponse = await _client.GetAsync($"/tarefas/{tarefaCriada.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Deve_Retornar_NotFound_Se_Tarefa_Nao_Existir_Para_Deletar()
    {
        var response = await _client.DeleteAsync("/tarefas/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
