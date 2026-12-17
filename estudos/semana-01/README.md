# Semana 1: C# moderno para quem vem de VB/Delphi

Objetivo: escrever C# idiomático de 2026 e começar o domínio do portfólio **com testes desde o primeiro dia**.
Exercícios: você escreve, o Claude revisa. Peça "revisa meu exercício X" ao terminar cada um.

## Mapa mental: legado → moderno

| Você conhece (VB/Delphi/WinForms) | Em C# moderno |
|---|---|
| `Dim x As Integer` / `var x: Integer` | `int x` ou `var x = 0` (tipagem estática inferida) |
| `Nothing` / `nil` e o medo de "Object reference not set" | Nullable reference types: `string` vs `string?`, avisos em tempo de compilação |
| `Button1_Click(sender, e)` / `OnClick := ...` | Delegates e eventos: `button.Click += (s, e) => ...` (lambda) |
| Loop `For Each` filtrando e somando à mão | LINQ: `pedidos.Where(p => p.Pago).Sum(p => p.Total)` |
| `TStringList`, `Collection`, `ArrayList` | `List<T>`, `Dictionary<TKey,TValue>`, coleções genéricas |
| `BackgroundWorker`, `DoEvents`, `Application.ProcessMessages` | `async`/`await` + `Task` + `CancellationToken` |
| `record` do Delphi / `Structure` do VB | `record` / `record struct`: imutáveis, igualdade por valor, `with` |
| `Select Case` | `switch` expression + pattern matching |

## Roteiro diário

**Dia 1: Ferramentas e base**
- Instalar o C# Dev Kit no VS Code (ou abrir no VS 2026); `dotnet --info`
- Git: `git init` na pasta `net-moderno`, primeiro commit, criar o repositório no GitHub
- Ler o [Tour do C#](https://learn.microsoft.com/dotnet/csharp/tour-of-csharp/overview): **só esta página de visão geral** (20 a 30 min). Ela dá o mapa da linguagem, mas **não ensina a sintaxe**. Não siga os links do meio do texto; pule as dicas para Java/JS/Python
- Fazer os [tutoriais de introdução ao C#](https://learn.microsoft.com/dotnet/csharp/tour-of-csharp/tutorials/) **1 a 5, em ordem**: Hello world, Numbers, Tuples and types, Branches and loops, List collection. São eles que ensinam a sintaxe usada no Exercício 1. O 6 (Pattern matching) fica para o Dia 3. Rodar localmente como file-based app: um `.cs` por lição em `estudos/semana-01/tutoriais/` e `dotnet run arquivo.cs`
- Exercício 1: app console que lê uma lista de produtos (nome, preço, estoque) e imprime os que estão com estoque baixo

**Dia 2: Generics, coleções e LINQ**

*Antes dos exercícios: sintaxe na prática (digitar e rodar, não só ler)*
1. [Tutorial: consultas com LINQ](https://learn.microsoft.com/dotnet/csharp/linq/get-started/walkthrough-writing-queries-linq): digitar em `tutoriais/linq.cs` como arquivo solto (`dotnet linq.cs`); as classes `Student` etc. vão **no fim** do arquivo. O tutorial manda criar projeto; não precisa
2. [LINQ: sintaxe de método x sintaxe de query](https://learn.microsoft.com/dotnet/csharp/fundamentals/statements/linq): leitura curta; o Exercício 2 pede as duas formas
3. [Generics](https://learn.microsoft.com/dotnet/csharp/fundamentals/types/generics) e [Generics no .NET](https://learn.microsoft.com/dotnet/standard/generics/) (esta mostra C# e **VB lado a lado**: `List(Of T)` ↔ `List<T>`)
4. [Interfaces](https://learn.microsoft.com/dotnet/csharp/fundamentals/types/interfaces): até "Implement an interface"; é o que o `IEntidade` do Exercício 3 exige
- Lambda (`p => p.Estoque < 10`) aparece no LINQ hoje e é estudada a fundo no Dia 3. Por ora: é uma função anônima de uma linha, "dado `p`, devolva isto"

*Exercícios*
- Exercício 2: dada uma `List<Pedido>`, use LINQ para total por cliente, top 3 produtos e pedidos do mês. Faça cada consulta nas duas sintaxes (método e query)
- Exercício 3: escreva um `Repositorio<T>` genérico em memória com `where T : IEntidade`

**Dia 3: Delegates, lambdas, records e pattern matching**
- Exercício 4: classe `Estoque` que dispara um evento `EstoqueBaixo` (como num WinForms) e um assinante que reage
- Exercício 5: modele `Dinheiro` e `Endereco` como `record`; use `with` para criar cópias alteradas
- Exercício 6: calcule o frete com `switch` expression sobre região e peso (pattern matching relacional `>`/`<`)

**Dia 4: async/await e nullable**
- Ler [Programação assíncrona](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/) e [Nullable](https://learn.microsoft.com/dotnet/csharp/fundamentals/null-safety/nullable-reference-types)
- Exercício 7: baixe 5 URLs em paralelo com `Task.WhenAll`, com cancelamento após 3s via `CancellationTokenSource`
- Exercício 8: explique no TIL, com suas palavras, por que `.Result` causa deadlock em WinForms (você provavelmente já viu isso acontecer)

**Dia 5: C# 12–14 + início do portfólio**
- Ler [What's new in C# 14](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-14)
- Criar `Pedidos.Dominio` e `Pedidos.Dominio.Tests` em `portfolio/` (receita abaixo)
- Modelar `Produto`, `Cliente`, `Pedido`, `ItemPedido` com regras: pedido sem itens é inválido; não vender acima do estoque; total calculado
- Escrever testes para cada regra **antes** ou junto do código

## Receita: projetos no portfólio (validada neste ambiente)

```powershell
cd portfolio
dotnet new classlib -o src/Pedidos.Dominio
dotnet sln add src/Pedidos.Dominio/Pedidos.Dominio.csproj
```

**Projeto de testes (xUnit v3 + Microsoft.Testing.Platform).** Não use `dotnet new xunit`: o template padrão ainda é xUnit v2 (VSTest) e escreve `Version=` nos pacotes, o que quebra o Central Package Management (erro `NU1008`). Crie o `.csproj` à mão:

```xml
<!-- tests/Pedidos.Dominio.Tests/Pedidos.Dominio.Tests.csproj -->
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <IsPackable>false</IsPackable>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="..\..\src\Pedidos.Dominio\Pedidos.Dominio.csproj" />
  </ItemGroup>
  <ItemGroup>
    <Using Include="Xunit" />
  </ItemGroup>
</Project>
```

```powershell
cd tests/Pedidos.Dominio.Tests
dotnet add package xunit.v3        # a versão vai sozinha para Directory.Packages.props
cd ../..
dotnet sln add tests/Pedidos.Dominio.Tests/Pedidos.Dominio.Tests.csproj
dotnet test
```

## O build vai reclamar, e isso é bom
`TreatWarningsAsErrors` + `AnalysisLevel latest-recommended` transformam avisos em erros. Exemplos reais:
- **CA1716:** um namespace chamado `Lib` é barrado porque `Lib` é palavra reservada do **VB** (`Declare ... Lib "user32"`)
- **CA1707:** sublinhado em nome de método é barrado, exceto nos projetos `*.Tests` (liberado no `Directory.Build.props`)

Leia o link da regra que aparece no erro e corrija; não silencie a regra. Cada erro desses é uma prática sênior aprendida.

## Checklist de saída da semana
- [ ] 8 exercícios revisados com o Claude
- [ ] `dotnet build` e `dotnet test` verdes em `portfolio/`
- [ ] Repositório no GitHub com commits pequenos e mensagens claras
- [ ] TIL preenchido nos 5 dias
