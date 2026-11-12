# english-service — Claude Instructions

English learning API split out of `i3rothers/my-assistant`: **dictionary** (words, quiz sessions), **tags**, **TOEIC** (parts 1–7, sessions).
Kid English is NOT here — it stays in MyAssistant. The web UI also stays in MyAssistant's client (`VITE_ENGLISH_API_URL`).

Public: `https://api.i3rothers.io.vn/english-service` (the app serves under path base `/english-service`).
Cluster: `http://english-service-80.servers.svc.cluster.local/english-service` (MyAssistant's MCP reads `/openapi/v1.json` from there and exposes every authenticated endpoint as an `english_*` tool — give endpoints a clear `Summary(...)`).

## Stack / layout

.NET 10, FastEndpoints 7, Mediator.SourceGenerator 3, EF Core 10 + SQL Server (own DB `EnglishService`), Firebase JWT auth (same Firebase project as MyAssistant; verified email required), Vogen typed ids, Ardalis ecosystem — same Clean Architecture as MyAssistant:

```
src/EnglishService.Core            aggregates (Dictionary*, EnglishAggregate=Tag, ToeicAggregate), replicas (UserAggregate, KnowledgeAggregate)
src/EnglishService.UseCases        commands/queries
src/EnglishService.Infrastructure  EF, query services, Kafka
src/EnglishService.Web             endpoints
tests/EnglishService.UnitTests
```

**Dev:** `dotnet run --project src/EnglishService.Web` (SQL Server via `dotnet user-secrets`, id `english-service-web`; migrations run on startup in Development).
**Migrations:** `dotnet ef migrations add <Name> -p src/EnglishService.Infrastructure -s src/EnglishService.Infrastructure -o Migrations`.
**Test:** `dotnet test EnglishService.slnx`.

DateTime convention: `DateTime` (not `DateTimeOffset`), stored as UTC+7: `DateTime.UtcNow.AddHours(7)`.

## Data shared with MyAssistant (Kafka, compacted topics, protobuf + Schema Registry, key = id, null = delete)

Partial table replicas — only the id plus the columns this service needs; never write to them from endpoints:
- consumes `my-assistant.knowledge-topic` → `KnowledgeTopics(Id, Title)` — TOEIC ↔ knowledge links, titles, validation. Backfill: MyAssistant `POST /api/knowledge/topics/republish`.
- consumes `user-service.user` (i3rothers/user-service) → `Users(Id, FirebaseUid, Email)` — ids shared by every service; user-service republishes all users on startup. A sign-in not replicated yet is resolved by calling user-service `GET /api/users/me` with the caller's token (`CurrentUserService`, `UserService:BaseUrl`), then stored in the replica.
- produces `english.dictionary-quiz-session` (`Id, UserId, StartedAt, Score`) on quiz submit → MyAssistant's calendar Dictionary slots.

`ReplicaConsumer` commits offsets only after saving. Kafka is off in Development (`Kafka:Enabled`).

## CI/CD

`.github/workflows/main.yml`: PR → tests. Push to `main` → tests → Docker build `registry.i3rothers.io.vn/english-service` + gitops tag bump (`shared/servers-values.yaml`, app `english-service`) on the org self-hosted runner → tag `v<run_id>`. `[spec]` commits skip deploy.
Config in K8s env: `ConnectionStrings__DefaultConnection`, optional `UserService__BaseUrl` (default cluster DNS), `Kafka__Enabled`, `Kafka__BootstrapServers`, `Kafka__SchemaRegistryUrl`. Never commit secrets.
