# english-service — Claude Instructions

English learning API split out of `i3rothers/my-assistant`: **dictionary** (words, quiz sessions), **tags**, **TOEIC** (parts 1–7, sessions).
Also owns **TOEIC media** (`MediaFiles`: part 1 images, part 1–4 audio; upload `POST /api/toeic/media/upload`, served anonymously at `/api/media/{id}`; URLs built from `MediaStorage:PublicBaseUrl` = the BFF). Kid English is in `kid-english-service`.

**Internal service** (no ingress): `http://english-service.servers.svc.cluster.local/english-service` (path base `/english-service`).
The only caller is the BFF `one-portal-english-be` (repo `i3rothers/one-portal-english`), which verifies the Firebase token, resolves the
shared user id with user-service and sends `X-User-Id`, `X-User-Firebase-Uid`, `X-User-Email`. `InternalUserAuthHandler`
trusts those headers — **never expose this service publicly** (no ingress, no CORS). One-off script:
`scripts/migrate-toeic-media.sql` (copies TOEIC media out of MyAssistant at the cut-over).

## Stack / layout

.NET 10, FastEndpoints 7, Mediator.SourceGenerator 3, EF Core 10 + SQL Server (own DB `EnglishService`), internal header auth (`X-User-*` from the BFF), Vogen typed ids, Ardalis ecosystem — same Clean Architecture as MyAssistant:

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

**Editing content keeps child ids.** Quiz history (session answers, FK restrict) and per-user scores (cascade) point at
question and answer ids, so updates edit children in place (`UseCases/Common/ChildSync`: pair by order, update, add,
remove the surplus) — never clear-and-recreate. Removing or deleting a question that has history answers 409
(`IToeicHistory`, `Result.Conflict`, mapped to 409 in `Web/Extensions/ResultExtensions`). Root words must exist, not be the
word itself and not form a cycle (`Dictionary/RootWordRules`).

DateTime convention: `DateTime` (not `DateTimeOffset`), stored as UTC+7: `DateTime.UtcNow.AddHours(7)`.

## Data shared with MyAssistant (Kafka, compacted topics, protobuf + Schema Registry, key = id, null = delete)

Partial table replicas — only the id plus the columns this service needs; never write to them from endpoints:
- consumes `my-assistant.knowledge-topic` → `KnowledgeTopics(Id, Title)` — TOEIC ↔ knowledge links, titles, validation. Backfill: MyAssistant `POST /api/knowledge/topics/republish`.
- consumes `user-service.user` (i3rothers/user-service) → `Users(Id, FirebaseUid, Email)` — ids shared by every service; user-service republishes all users on startup. A user not replicated yet is stored from the BFF's `X-User-*` headers (`CurrentUserService`).
- produces `english.dictionary-quiz-session` (`Id, UserId, StartedAt, Score`) on quiz submit → MyAssistant's calendar Dictionary slots.

`ReplicaConsumer` commits offsets only after saving. Kafka is off in Development (`Kafka:Enabled`).

## CI/CD

`.github/workflows/main.yml`: PR → tests. Push to `main` → tests → Docker build `registry.i3rothers.io.vn/english-service` + gitops tag bump (`shared/servers-values.yaml`, app `english-service`) on the org self-hosted runner → tag `v<run_id>`. `[spec]` commits skip deploy.
Config in K8s env: `ConnectionStrings__DefaultConnection`, `MediaStorage__PublicBaseUrl` (default `https://api.i3rothers.io.vn/one-portal-english`), `Kafka__Enabled`, `Kafka__BootstrapServers`, `Kafka__SchemaRegistryUrl`. Never commit secrets.
