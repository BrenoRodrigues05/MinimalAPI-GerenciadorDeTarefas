# 📝 Gerenciador de Tarefas (Minimal API)

Este projeto é um **Gerenciador de Tarefas** construído com **.NET 8**, utilizando **Minimal APIs** e **Entity Framework Core (InMemory)**.  
Ele permite **criar, listar, atualizar e deletar tarefas**, e inclui **testes automatizados** com **xUnit**.

---

## 🚀 Tecnologias Utilizadas

- **.NET 8**
- **Entity Framework Core InMemory**
- **Minimal APIs**
- **Swagger (Swashbuckle)**
- **xUnit**
- **Microsoft.AspNetCore.Mvc.Testing**

---

## 📁 Estrutura do Projeto

📦 GerenciadorDeTarefas
┣ 📜 Program.cs # Contém toda a configuração e endpoints da API
┣ 📜 TarefasDeleteTests.cs # Testes automatizados com xUnit


---

## ⚙️ Configuração do Projeto

### 🧱 Banco de Dados
A aplicação utiliza um **banco em memória**, configurado com o `UseInMemoryDatabase("TarefasDB")`, ideal para **testes e protótipos**.  
Não é necessário instalar ou configurar nenhum banco de dados externo.

```csharp
builder.Services.AddDbContext<GerenciadorDeTarefasContext>(options =>
    options.UseInMemoryDatabase("TarefasDB"));


▶️ Como Executar o Projeto

1️⃣ Clonar o repositório

git clone https://github.com/seu-usuario/gerenciador-tarefas.git
cd gerenciador-tarefas

2️⃣ Restaurar dependências

dotnet restore

3️⃣ Rodar a aplicação

dotnet run


A API será executada em:

https://localhost:5001


🧪 Executar os Testes

O projeto inclui testes automatizados de deleção de tarefas.

dotnet test


📖 Documentação da API (Swagger)

Ao executar o projeto em modo Development, o Swagger UI fica disponível em:

https://localhost:5001/swagger

🧑‍💻 Autor

Desenvolvido por Breno Rodrigues Dos Santos

Projeto criado para demonstração de Minimal APIs + EF InMemory + Testes xUnit.

