# english-service

English learning content API: a dictionary, tags, TOEIC items for parts 1–7, and per-user word and TOEIC question
scores for an offline-first learning PWA. It is one of the internal .NET services of a personal microservices platform
(architecture: [platform-architecture](https://github.com/kinhnv/platform-architecture)).

## How it fits in

```mermaid
flowchart LR
  PWA["English PWA"] -- "Firebase ID token" --> BFF["english-be (BFF)"]
  Admin["One Portal English (admin)"] -- "Firebase ID token" --> ABFF["one-portal-english-be (BFF)"]
  BFF & ABFF -- "X-User-* headers" --> SVC["english-service"]
  SVC --> DB[("SQL Server: EnglishService")]
  K[("Kafka: knowledge topic")] -- "replica" --> SVC
```

The service has no public ingress. BFFs verify the Firebase token, resolve the shared user id and call this service
inside the cluster with `X-User-*` headers.

## Stack

.NET 10 · FastEndpoints · Mediator (source-generated CQRS) · EF Core 10 + SQL Server · Vogen typed ids · Kafka consumer
(protobuf, compacted topic) · Clean Architecture

```
src/EnglishService.Core            aggregates and domain rules
src/EnglishService.UseCases        commands and queries
src/EnglishService.Infrastructure  EF Core, query services, Kafka
src/EnglishService.Web             HTTP endpoints
tests/EnglishService.UnitTests     unit tests and API contract (snapshot) tests
```

## Design decisions worth a look

- **One aggregate for seven TOEIC parts.** `ToeicItem` covers every part; all per-part rules (fields used, question and
  answer counts, part 6 blanks, idempotency key) live in one place, `ToeicPartRules`. Updates edit children in place, so
  ids stay stable for links and scores.
- **Idempotent score sync.** The PWA sends score deltas in batches with a client-made `batchId`. The batch row and the
  score changes commit in one transaction, so a retried batch is applied exactly once.
- **One-time import keys.** Scripts upload items through a single-use key: only its SHA-256 is stored, it expires after
  30 minutes and is consumed in the same transaction as the import (a failed import keeps the key).
- **Data ownership.** The service owns its database; data from other services arrives as a partial replica fed by a
  compacted Kafka topic, never through cross-database queries.
- **API contract tests.** The real app runs against SQL Server with the real migrations and compares responses with
  committed JSON snapshots.

## Run locally

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your SQL Server connection string>" \
  --project src/EnglishService.Web
dotnet run --project src/EnglishService.Web   # migrations run on startup in Development
dotnet test EnglishService.slnx               # contract tests need MSSQL_TEST_CONNECTION
```

This is a public copy for reading; build and deployment run from a private repository.
