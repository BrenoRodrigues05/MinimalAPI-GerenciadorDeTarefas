using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tarefas_Test;

public class TarefasPutTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public TarefasPutTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Deve_Atualizar_Tarefa()
    {
        // Arrange: cria uma tarefa primeiro
        var tarefa = new Tarefa { Nome = "Aprender PUT", Concluida = false };
        var createResponse = await _client.PostAsJsonAsync("/tarefas", tarefa);
        var tarefaCriada = await createResponse.Content.ReadFromJsonAsync<Tarefa>();

        // Act: atualiza a tarefa
        var tarefaAtualizada = new Tarefa { Nome = "Aprender PUT - atualizado", Concluida = true };
        var updateResponse = await _client.PutAsJsonAsync($"/tarefas/{tarefaCriada!.Id}", tarefaAtualizada);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

        // Verifica se realmente foi atualizado
        var getResponse = await _client.GetFromJsonAsync<Tarefa>($"/tarefas/{tarefaCriada.Id}");
        Assert.NotNull(getResponse);
        Assert.Equal("Aprender PUT - atualizado", getResponse!.Nome);
        Assert.True(getResponse.Concluida);
    }

    [Fact]
    public async Task Deve_Retornar_NotFound_Se_Tarefa_Nao_Existir_Para_Atualizar()
    {
        var tarefaAtualizada = new Tarefa { Nome = "Inexistente", Concluida = true };

        var response = await _client.PutAsJsonAsync("/tarefas/9999", tarefaAtualizada);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
