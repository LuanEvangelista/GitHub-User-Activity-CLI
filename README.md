# GitHub User Activity CLI

Aplicação de linha de comando feita em C# com .NET 8 para consultar e exibir a atividade recente de um usuário do GitHub diretamente no terminal.

O projeto consome a API pública do GitHub, interpreta os eventos retornados e apresenta um resumo mais legível para o usuário, como pushes, stars, issues e criações de branches ou repositórios.

## Funcionalidades

- Consulta a atividade recente de qualquer usuário público do GitHub
- Exibe os eventos em formato amigável no terminal
- Agrupa eventos por repositório e tipo
- Resume `PushEvent` com total de commits enviados
- Trata erros de uso incorreto da CLI
- Informa quando o usuário não existe
- Informa quando não há atividade recente disponível

## Tecnologias utilizadas

- C#
- .NET 8
- `HttpClient` para consumo da API
- `System.Text.Json` para desserialização dos dados

## Como funciona

A aplicação recebe um nome de usuário como argumento via terminal, faz uma requisição para:

```text
https://api.github.com/users/{username}/events
```

Depois disso, os eventos retornados são desserializados, agrupados por repositório e tipo, e convertidos em mensagens mais fáceis de ler.

Exemplos de saída:

- `PushEvent` -> mostra quantos commits foram enviados
- `WatchEvent` -> mostra quando o usuário deu estrela em um repositório
- `IssuesEvent` -> mostra ações relacionadas a issues
- `CreateEvent` -> mostra criação de branch, tag ou repositório

## Pré-requisitos

Antes de executar o projeto, você precisa ter instalado:

- [.NET 8 SDK](https://dotnet.microsoft.com/download)

Para conferir se o .NET está instalado:

```bash
dotnet --version
```

## Como executar o projeto

Clone o repositório:

```bash
git clone https://github.com/seu-usuario/GitHub-User-Activity-CLI.git
```

Entre na pasta do projeto:

```bash
cd GitHub-User-Activity-CLI/github-activity
```

Execute a aplicação informando o username:

```bash
dotnet run -- <username>
```

## Exemplo de uso

Comando:

```bash
dotnet run -- LuanEvangelista
```

Exemplo de saída:

```text
Output:
- Pushed 3 commits to LuanEvangelista/meu-repositorio
- Starred dotnet/runtime
- Opened in LuanEvangelista/outro-repositorio
- Created main in LuanEvangelista/projeto-teste
```

Observação: a saída real depende da atividade pública recente do usuário consultado no momento da execução.

## Regras de uso da CLI

A aplicação espera exatamente um argumento: o nome de usuário do GitHub.

Uso esperado:

```bash
dotnet run -- <username>
```

Exemplo:

```bash
dotnet run -- LuanEvangelista
```

## Estrutura do projeto

```text
GitHub-User-Activity-CLI
├── README.md
└── github-activity
    ├── github-activity.csproj
    ├── github-activity.sln
    ├── Program.cs
    ├── Model
    │   └── GitHubEvent.cs
    └── Properties
        └── launchSettings.json
```

### Arquivos principais

#### `Program.cs`

Responsável por:

- validar os argumentos recebidos pela linha de comando
- montar a URL da API do GitHub
- realizar a requisição HTTP
- desserializar o JSON retornado
- agrupar os eventos
- formatar e exibir a saída no terminal

#### `Model/GitHubEvent.cs`

Contém as classes de modelo usadas para representar os dados retornados pela API:

- `GitHubEvent`
- `Repo`
- `Payload`
- `CommitDetails`

## Tipos de eventos tratados com formatação personalizada

Atualmente o projeto possui tratamento específico para:

- `PushEvent`
- `WatchEvent`
- `IssuesEvent`
- `CreateEvent`

Outros tipos de evento também podem aparecer, mas serão exibidos em um formato genérico.

## Possíveis melhorias futuras

- Adicionar testes automatizados
- Melhorar a internacionalização das mensagens
- Exibir data e hora dos eventos
- Criar paginação ou limite customizável de resultados
- Tratar mais tipos de eventos da API do GitHub
- Publicar como ferramenta global do .NET CLI

## Objetivo do projeto

Este projeto foi desenvolvido com foco em prática de:

- consumo de APIs REST
- manipulação de JSON
- criação de aplicações de linha de comando
- organização básica de projeto em .NET
- tratamento de erros e validação de entrada

## Referencia do desafio
Este projeto foi desenvolvido com base no desafio proposto pelo roadmap.sh:

https://roadmap.sh/projects/github-user-activity
