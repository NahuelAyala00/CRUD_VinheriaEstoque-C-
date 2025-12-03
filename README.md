# 🧾 Vinheria Agnello – Estoque (C# + Entity Framework Core + SQLite)

Este projeto é um módulo de **persistência de dados** do sistema da Vinheria Agnello, desenvolvido em **C#** como aplicação de console, utilizando:

- .NET (Console App)
- **Entity Framework Core 8**
- **SQLite** como banco de dados local

O objetivo é demonstrar o uso de **CRUD completo** (Create, Read, Update, Delete) para o controle de estoque de vinhos e produtos da Vinheria Agnello.

---

## 📦 Funcionalidades

A aplicação de console permite:

- ✅ **Cadastrar produtos** (Create)
- ✅ **Listar produtos cadastrados** (Read)
- ✅ **Atualizar informações de um produto** (Update)
- ✅ **Excluir produtos do estoque** (Delete)
- ✅ Persistência dos dados em um banco **SQLite** (`vinheria_estoque_cs.db`)

Cada produto possui os seguintes campos:

- `Id` (inteiro, chave primária)
- `Nome` (string)
- `Tipo` (string – Tinto, Branco, Rosé, etc.)
- `Preco` (double)
- `Quantidade` (int)

---

## 🏗️ Estrutura do Projeto

```text
VinheriaEstoqueCS/
 ├── VinheriaEstoqueCS.csproj
 ├── Program.cs          ← Menu principal e operações de CRUD
 ├── Produto.cs          ← Entidade Produto (modelo de domínio)
 └── VinheriaContext.cs  ← DbContext (configuração do EF Core + SQLite)
```

---

## 🗄️ Entidade: `Produto.cs`

```csharp
namespace VinheriaEstoqueCS
{
    public class Produto
    {
        public int Id { get; set; }              // chave primária
        public string Nome { get; set; } = "";   // nome do vinho/produto
        public string Tipo { get; set; } = "";   // Tinto, Branco, Rosé...
        public double Preco { get; set; }        // preço unitário
        public int Quantidade { get; set; }      // quantidade em estoque
    }
}
```

---

## 🗃️ Contexto de banco de dados: `VinheriaContext.cs`

```csharp
using Microsoft.EntityFrameworkCore;

namespace VinheriaEstoqueCS
{
    public class VinheriaContext : DbContext
    {
        public DbSet<Produto> Produtos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Banco SQLite criado na pasta do projeto
            optionsBuilder.UseSqlite("Data Source=vinheria_estoque_cs.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Define o nome da tabela
            modelBuilder.Entity<Produto>().ToTable("Produtos");
        }
    }
}
```

---

## 🎛️ Lógica de aplicação: `Program.cs`

O arquivo `Program.cs` contém:

- Um **menu interativo** no console
- Opções para:
  - `1` – Listar produtos
  - `2` – Cadastrar produto
  - `3` – Atualizar produto
  - `4` – Excluir produto
  - `0` – Sair

O `DbContext` é criado uma vez no início da aplicação:

```csharp
using var db = new VinheriaContext();
db.Database.EnsureCreated(); // garante que o banco e a tabela existem
```

Cada operação (listar, cadastrar, atualizar, excluir) é implementada em métodos separados que utilizam o `VinheriaContext` para acessar o banco SQLite por meio do Entity Framework Core.

---

## ▶️ Como executar o projeto

### 1. Pré-requisitos

- .NET SDK instalado (versão compatível com `net8.0` ou `net9.0`)
- Acesso ao terminal/PowerShell

### 2. Restaurar pacotes (se necessário)

Na pasta do projeto:

```bash
dotnet restore
```

### 3. Rodar a aplicação

```bash
dotnet run
```

O menu será exibido no console e você poderá interagir digitando o número da opção desejada.

---

## 💾 Banco de dados

- Banco utilizado: **SQLite**
- Arquivo gerado: `vinheria_estoque_cs.db`
- Tabela: `Produtos`

A criação do banco e da tabela é feita automaticamente pelo Entity Framework Core através do comando:

```csharp
db.Database.EnsureCreated();
```

---

## 📝 Sugestão de evidências para a entrega (FIAP)

Para o relatório/documento (.docx), recomenda-se incluir:

1. **Screenshot do menu inicial** da aplicação.
2. **Screenshot do cadastro de produto** (opção 2 preenchida).
3. **Screenshot da listagem de produtos** (opção 1 após cadastro).
4. **Screenshot da atualização** de um produto (opção 3).
5. **Screenshot da exclusão** de um produto (opção 4).
6. Trechos de código de:
   - `Produto.cs`
   - `VinheriaContext.cs`
   - `Program.cs` (principalmente o menu e uma operação de CRUD)

---

## 📚 Tecnologias Utilizadas

- C# (.NET Console)
- Entity Framework Core 8
- SQLite
- LINQ para consultas

---

## 🎯 Objetivo Acadêmico

Este projeto demonstra, na prática:

- Implementação de **persistência de dados** com C#
- Uso de **ORM (Entity Framework Core)** para mapear classes para tabelas
- Operações de **CRUD** em um contexto de estoque de produtos
- Integração entre aplicação de console e banco SQLite

Ideal para ser utilizado como parte da Fase 4 do projeto **Vinheria Agnello**, complementando a solução de persistência local em Android (Room) com uma solução em C#.
