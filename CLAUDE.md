# english-service — Claude Instructions

English **content** API: **dictionary** words, **tags**, **TOEIC** items of parts 1–7 (admin, through One Portal English),
plus per-user **word and TOEIC question scores** for the English learning PWA (`WordScores`, `ToeicQuestionScores`,
`ScoreSyncBatches`; `Learning*` code).
Kid English is in `kid-english-service`.

**Internal service** (no ingress): `http://english-service.services.svc.cluster.local/english-service` (path base `/english-service`).
Callers are the BFFs `one-portal-english-be` (repo `i3rothers/one-portal-english`, admin) and `english-be` (repo
`i3rothers/english`, learning PWA: only `GET /api/english/app/content` and `POST /api/english/app/scores/sync`). Each
verifies the Firebase token, resolves the shared user id with user-service and sends `X-User-Id`, `X-User-Firebase-Uid`, `X-User-Email`. `InternalUserAuthHandler`
trusts those headers — **never expose this service publicly** (no ingress, no CORS).

## Stack / layout

.NET 10, FastEndpoints 7, Mediator.SourceGenerator 3, EF Core 10 + SQL Server (own DB `EnglishService`), internal header auth (`X-User-*` from the BFF), Vogen typed ids, Ardalis ecosystem — same Clean Architecture as MyAssistant:

```
src/EnglishService.Core            aggregates (Dictionary*, EnglishAggregate=Tag, ToeicAggregate), replica (KnowledgeAggregate), MediaAggregate
src/EnglishService.UseCases        commands/queries
src/EnglishService.Infrastructure  EF, query services, Kafka
src/EnglishService.Web             endpoints
tests/EnglishService.UnitTests
```

**Dev:** `dotnet run --project src/EnglishService.Web` (SQL Server via `dotnet user-secrets`, id `english-service-web`; migrations run on startup in Development).
**Migrations:** `dotnet ef migrations add <Name> -p src/EnglishService.Infrastructure -s src/EnglishService.Infrastructure -o Migrations`.
**Test:** `dotnet test EnglishService.slnx`.

**TOEIC model**: one aggregate `ToeicItem` (Core/ToeicAggregate) for all parts — stimulus fields (Title, Text, ImageUrl,
AudioUrl, Explanation), Passages (part 7), Questions → Answers, tag and knowledge links. **All per-part rules live in
`ToeicPartRules`** (fields used, question/answer counts, part 6 blanks, idempotency key); `ToeicItem.Create/Update` validate
the whole item and edit children in place (ids stable). The seven REST resources (`Web/Toeic/Part*Endpoints.cs`) keep
their routes and JSON and map to the same commands (`UseCases/Toeic/ToeicItems.cs`, `ImportToeicItems.cs`).
**One-time import keys** (`ToeicImportKeys` table, `Web/Toeic/ImportKeyEndpoints.cs`): `POST /api/toeic/import-keys {part}`
(user) → random key (only its SHA-256 stored, 30 min); `POST /api/toeic/import-keys/{key}/import` is **anonymous** (the key is
the credential) and runs that part's normal import on the body. The key row is deleted in the same transaction as the
import: 200 commits (key used up), 4xx rolls back (key kept). For scripts uploading items with image/audio.
`PUT /api/toeic/word-links {part, links:[{itemId, orderIndex, wordIds}]}` sets the words of existing questions in bulk
(replaces per listed question, all or nothing; `UseCases/Toeic/LinkToeicWords.cs`).
`PUT /api/toeic/knowledge-links {part, links:[{itemId, orderIndex, knowledgeIds}]}` links questions to knowledge-service
lessons (table `ToeicQuestionKnowledges`, ids only, not replicated; the PWA gets them as `knowledgeIds` per question in app content).
`PUT /api/toeic/item-tags {part, items:[{itemId, tagIds}]}` re-tags existing items in bulk (replaces, all or nothing).
`PUT /api/toeic/explanations {part, explanations:[{itemId, orderIndex?, explanation}]}` sets explanations of existing
items in bulk (no orderIndex = item level, used by parts 1, 2, 5; else that question; blank clears; all or nothing).
Root words must exist, not be the word itself and not form a cycle (`Dictionary/RootWordRules`).

**Learning scores** (`Infrastructure/Services/LearningService`): the PWA sends score **deltas** in a batch with a
client-made `batchId` (`entries` for words, `toeicEntries` for TOEIC questions); the batch row and the score changes
commit in one `SaveChanges`, so a retried batch is applied once. `UserId` is the `X-User-Id` value (no user replica).
The same batch carries `hardMarks [{itemId, line, marked}]` (listening script lines marked "can't hear", applied in order)
→ table `ToeicHardLines(Id, UserId, ItemId, Line)`; the answer has all the user's `hardLines`. Lines are text, so an
edited script leaves stale marks unmatched; deleting an item deletes its marks.
Deleting a word/question deletes its scores. `GET /api/english/app/content` = all words + every TOEIC item, text only (parts 1–4 flag `hasImage`/`hasAudio`; files by URL).

**API contract tests** (`tests/.../Api`, snapshots in `__snapshots__`) run the real app on SQL Server with the real
migrations: `MSSQL_TEST_CONNECTION="Server=localhost,14333;User Id=sa;Password=…;TrustServerCertificate=true" dotnet test`
(skipped without it). A changed response fails the test and writes `<name>.json.actual`; re-record deliberately with
`UPDATE_SNAPSHOTS=1`.

DateTime convention: `DateTime` (not `DateTimeOffset`), stored as UTC+7: `DateTime.UtcNow.AddHours(7)`.

## Kafka

Consumes `my-assistant.knowledge-topic` (compacted, protobuf) → replica `KnowledgeTopics(Id, Title)` used to link TOEIC
items; my-assistant is stopped, so the replica keeps its last state. Nothing is produced. Kafka is off in Development.

## CI/CD

`.github/workflows/main.yml`: PR → tests. Push to `main` → tests → Docker build `registry.i3rothers.io.vn/english-service` + gitops tag bump (`shared/servers-values.yaml`, app `english-service`) on the org self-hosted runner → tag `v<run_id>`. `[spec]` commits skip deploy.
Config in K8s env: `ConnectionStrings__DefaultConnection`, `MediaStorage__PublicBaseUrl` (default `https://api.i3rothers.io.vn/one-portal-english`), `Kafka__Enabled`, `Kafka__BootstrapServers`, `Kafka__SchemaRegistryUrl`. Never commit secrets.
