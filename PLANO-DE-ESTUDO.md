# Plano de estudo: de desktop legado a Backend .NET Sênior

**Alvo:** Backend .NET Sênior (APIs) · **Stack:** .NET 10 LTS / C# 14 · **Nuvem:** AWS · **Ritmo:** 6h/dia, 10 semanas
**Depois:** fase 2 com Angular (front mais pedido junto ao .NET)

> Posicionamento: *"Sênior que entende domínio e legado (WinForms, VB, Delphi) e domina a stack .NET moderna."*
> Nas vagas analisadas (dez/2026), modernização de legado aparece como **diferencial**.

## Rotina diária (6h)

| Bloco | Tempo | O quê |
|---|---|---|
| Teoria | 1h | Links do Microsoft Learn da semana |
| Portfólio | 3h30 | Projeto `portfolio/` (sistema de pedidos e estoque) |
| Prática + revisão | 1h | Exercícios de `estudos/semana-NN/` e revisão de código com o Claude |
| Diário | 30min | `estudos/semana-NN/TIL.md` ("Today I Learned") |

A partir da **semana 5**: um bloco diário de candidaturas (Gupy, Sólides, LinkedIn).

---

## Semana 1: C# moderno para quem vem de VB/Delphi
- [ ] .NET CLI (`dotnet new/build/run/test`), Git básico, VS Code + C# Dev Kit ou VS 2026
- [ ] Tipos, generics, coleções, LINQ (sintaxe de método e de consulta)
- [ ] Delegates, lambdas, `Func`/`Action`, eventos (ponte com os eventos do WinForms)
- [ ] Nullable reference types, `record`, pattern matching, `switch` expressions
- [ ] `async/await` a fundo: `Task`, `CancellationToken`, por que nunca usar `.Result`/`.Wait()`
- [ ] C# 12–14: primary constructors, collection expressions, `field`, extension members
- **Entrega:** projeto `Pedidos.Dominio` (entidades e regras) + `Pedidos.Dominio.Tests` com xUnit v3
- 📚 [Tour do C#](https://learn.microsoft.com/dotnet/csharp/tour-of-csharp/overview) · [Trilha: Build .NET applications with C#](https://learn.microsoft.com/training/paths/build-dotnet-applications-csharp/) · [Async](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/) · [Nullable](https://learn.microsoft.com/dotnet/csharp/fundamentals/null-safety/nullable-reference-types) · [Pattern matching](https://learn.microsoft.com/dotnet/csharp/fundamentals/patterns/pattern-matching) · [LINQ](https://learn.microsoft.com/dotnet/csharp/linq/) · [C# 14](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-14)

## Semana 2: Runtime, hosting e testes
- [ ] Generic Host, DI (lifetimes: singleton, scoped, transient), Configuration, Options pattern, `ILogger`
- [ ] Worker Service com `BackgroundService`
- [ ] GC, `IDisposable`/`using`, value vs reference types, `struct` vs `class`
- [ ] Testes: AAA, nomes `Metodo_Cenario_Resultado`, `[Theory]`, cobertura (`dotnet test --coverage`)
- **Entrega:** domínio com testes cobrindo as regras + worker simples
- 📚 [Generic Host](https://learn.microsoft.com/dotnet/core/extensions/generic-host) · [DI](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection/overview) · [Tutorial de DI](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection/usage) · [Logging](https://learn.microsoft.com/dotnet/core/extensions/logging/overview) · [Worker services](https://learn.microsoft.com/dotnet/core/extensions/workers) · [dotnet test](https://learn.microsoft.com/dotnet/core/tools/dotnet-test)

## Semana 3: ASP.NET Core Web API
- [ ] Pipeline e middleware, roteamento, model binding
- [ ] Minimal APIs (`TypedResults`, `Results<T1,T2>`, route groups) **e** Controllers (`[ApiController]`)
- [ ] Validação, `ProblemDetails`, tratamento global de erros
- [ ] OpenAPI nativo (`AddOpenApi`), versionamento, paginação
- **Entrega:** `Pedidos.Api` com endpoints de produtos e pedidos
- 📚 [Trilha: ASP.NET Core fundamentals](https://learn.microsoft.com/training/paths/aspnet-core-fundamentals/) · [Minimal APIs](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis?view=aspnetcore-10.0) · [Tutorial Minimal API](https://learn.microsoft.com/aspnet/core/tutorials/min-web-api?view=aspnetcore-10.0) · [Respostas/TypedResults](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/responses?view=aspnetcore-10.0) · [Erros em APIs](https://learn.microsoft.com/aspnet/core/fundamentals/error-handling-api?view=aspnetcore-10.0) · [OpenAPI](https://learn.microsoft.com/aspnet/core/fundamentals/openapi/overview?view=aspnetcore-10.0)

## Semana 4: Dados
- [ ] EF Core 10: DbContext, relacionamentos, migrations, tracking vs no-tracking
- [ ] Performance: N+1, projeções com `Select`, paginação keyset, split queries
- [ ] Dapper para consultas críticas (é aqui que o seu SQL forte rende)
- [ ] SQL Server **e** PostgreSQL, transações, índices, concorrência otimista
- **Entrega:** persistência real com migrations
- 📚 [EF Core](https://learn.microsoft.com/ef/core/) · [Consultas eficientes](https://learn.microsoft.com/ef/core/performance/efficient-querying) · [EF Core vs Dapper](https://learn.microsoft.com/dotnet/architecture/modern-web-apps-azure/work-with-data-in-asp-net-core-apps#ef-core-or-micro-orm)

## Semana 5: Arquitetura e testes de integração · **começam as candidaturas**
- [ ] SOLID, Clean Architecture, DDD tático (entidades, value objects, agregados), CQRS sem exagero
- [ ] Testes de integração com `WebApplicationFactory` + Testcontainers (banco real em Docker)
- [ ] ✅ **Checkpoint:** explicar sem consultar: pipeline do ASP.NET Core, DI lifetimes, EF tracking, `async/await`
- **Entrega:** refatoração em camadas + suíte de integração
- 📚 [Clean Architecture](https://learn.microsoft.com/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures#clean-architecture) · [DDD e CQRS](https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/) · [Testes de integração](https://learn.microsoft.com/aspnet/core/test/integration-tests?view=aspnetcore-10.0)

## Semana 6: Sistemas distribuídos
- [ ] Docker e docker-compose (API + banco + Redis + RabbitMQ)
- [ ] Cache com `HybridCache` + Redis
- [ ] RabbitMQ: idempotência, retry, dead-letter, padrão Outbox
- [ ] Resiliência de `HttpClient` (`Microsoft.Extensions.Http.Resilience`)
- **Entrega:** worker que processa pedidos via fila
- 📚 [Containerizar app .NET](https://learn.microsoft.com/dotnet/core/docker/build-container) · [HybridCache](https://learn.microsoft.com/aspnet/core/performance/caching/hybrid?view=aspnetcore-10.0) · [Hosted services](https://learn.microsoft.com/aspnet/core/fundamentals/host/hosted-services?view=aspnetcore-10.0)

## Semana 7: AWS, CI/CD e observabilidade
- [ ] AWS SDK para .NET: SQS/SNS, S3, Secrets Manager; deploy em ECS (Fargate) ou Lambda (free tier)
- [ ] GitHub Actions: build, test e publicação de imagem (noções de Azure DevOps)
- [ ] OpenTelemetry (logs, métricas, traces) + Aspire Dashboard; Aspire para orquestração local
- [ ] ✅ **Checkpoint:** CI verde no GitHub e API rodando na AWS
- 📚 [OpenTelemetry + Aspire Dashboard](https://learn.microsoft.com/dotnet/core/diagnostics/observability-otlp-example) · AWS: documentação oficial do AWS SDK for .NET (fora do Learn)

## Semana 8: Segurança e performance
- [ ] JWT Bearer, OAuth2/OIDC, autorização por políticas e roles, `dotnet user-jwts`
- [ ] OWASP Top 10 aplicado a APIs, gestão de secrets
- [ ] BenchmarkDotNet, profiling, armadilhas de async; Kubernetes (conceitos)
- **Entrega:** auth na API + relatório de performance no README
- 📚 [JWT Bearer](https://learn.microsoft.com/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0) · [Auth em Minimal APIs](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/security?view=aspnetcore-10.0) · [Políticas](https://learn.microsoft.com/aspnet/core/security/authorization/policies?view=aspnetcore-10.0)

## Semana 9: Modernização de legado (seu diferencial)
- [ ] Migrar um app WinForms .NET Framework 4.8 para .NET 10 (`net10.0-windows`)
- [ ] Ferramenta atual: **GitHub Copilot modernization** (VS 2026). O *.NET Upgrade Assistant está descontinuado*, mas ainda é a opção para **VB.NET**
- [ ] Generic Host/DI dentro do WinForms; extrair regras de negócio para a API (padrão strangler fig)
- [ ] IA no desenvolvimento (Copilot/Claude Code), pedida em várias vagas
- **Entrega:** 2º repositório "antes e depois" da migração
- 📚 [Portar .NET Framework → .NET](https://learn.microsoft.com/dotnet/core/porting/framework-overview) · [Upgrade WinForms com Copilot](https://learn.microsoft.com/dotnet/desktop/winforms/migration/how-to-upgrade-winforms) · [Generic Host no WinForms](https://learn.microsoft.com/dotnet/desktop/winforms/advanced/how-to-use-host-builder) · [Upgrade Assistant (VB)](https://learn.microsoft.com/dotnet/core/porting/upgrade-assistant-overview)

## Semana 10: Entrevistas
- [ ] System design: API escalável com fila, cache, banco e observabilidade
- [ ] Live coding (katas com tempo), perguntas de C# internals (GC, async state machine, boxing, `IDisposable`)
- [ ] Histórias STAR: legado → experiência sênior (domínio, migração, sistemas críticos)
- [ ] CV, LinkedIn, README dos repositórios com ADRs e diagrama
- [ ] ✅ **Checkpoint final:** simulação de entrevista técnica com o Claude

---

## Registro de progresso
| Semana | Início | Fim | Entrega OK | Observações |
|---|---|---|---|---|
| 1 | 2026-12-17 | | | Dia 1 concluído: Git/GitHub, tutoriais 1–5, Ex01 aprovado |
| 2 | | | | |
| 3 | | | | |
| 4 | | | | |
| 5 | | | | |
| 6 | | | | |
| 7 | | | | |
| 8 | | | | |
| 9 | | | | |
| 10 | | | | |
