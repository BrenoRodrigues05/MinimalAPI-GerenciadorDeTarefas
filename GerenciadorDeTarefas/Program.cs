using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configurar banco de dados em memória (para testes)
builder.Services.AddDbContext<GerenciadorDeTarefasContext>(options =>
    options.UseInMemoryDatabase("TarefasDB"));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// =====================
// Endpoints Minimal API
// =====================

// Criar uma tarefa
app.MapPost("/tarefas", async (GerenciadorDeTarefasContext db, Tarefa tarefa) =>
{
    db.Tarefas.Add(tarefa);
    await db.SaveChangesAsync();
    return Results.Created($"/tarefas/{tarefa.Id}", tarefa);
});

// Listar todas as tarefas
app.MapGet("/tarefas", async (GerenciadorDeTarefasContext db) =>
    await db.Tarefas.ToListAsync());

// Buscar uma tarefa por Id
app.MapGet("/tarefas/{id}", async (GerenciadorDeTarefasContext db, int id) =>
    await db.Tarefas.FindAsync(id)
        is Tarefa tarefa
            ? Results.Ok(tarefa)
            : Results.NotFound());

// Atualizar uma tarefa
app.MapPut("/tarefas/{id}", async (GerenciadorDeTarefasContext db, int id, Tarefa input) =>
{
    var tarefa = await db.Tarefas.FindAsync(id);
    if (tarefa is null) return Results.NotFound();

    tarefa.Nome = input.Nome;
    tarefa.Concluida = input.Concluida;

    await db.SaveChangesAsync();
    return Results.NoContent();
});

// Deletar uma tarefa
app.MapDelete("/tarefas/{id}", async (GerenciadorDeTarefasContext db, int id) =>
{
    var tarefa = await db.Tarefas.FindAsync(id);
    if (tarefa is null) return Results.NotFound();

    db.Tarefas.Remove(tarefa);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();

// =====================
// Contexto
// =====================
public class GerenciadorDeTarefasContext : DbContext
{
    public GerenciadorDeTarefasContext(DbContextOptions<GerenciadorDeTarefasContext> options)
        : base(options) { }

    public DbSet<Tarefa> Tarefas { get; set; }
}

// =====================
// Entidade
// =====================
public class Tarefa
{
    public int Id { get; set; }
    public string? Nome { get; set; }
    public bool Concluida { get; set; }
}
public partial class Program { }
