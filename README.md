# Translation Monorepo

A .NET 10 backend monorepo for managing application translations, built around **CQRS**, **domain events**, and an **outbox → message broker → projection** pipeline.

The current implementation contains one application, `Translations`, which manages languages (create, edit, remove) and exposes a denormalized read model of languages.

---

## Table of contents

- [Overview](#overview)
- [Repository layout](#repository-layout)
- [Technology stack](#technology-stack)
- [Getting started](#getting-started)
- [HTTP API](#http-api)
- [Architecture](#architecture)
  - [CQRS](#cqrs)
  - [Write side: commands](#write-side-commands)
  - [Read side: queries and projections](#read-side-queries-and-projections)
- [Event sourcing and event-driven flow](#event-sourcing-and-event-driven-flow)
  - [Aggregates and domain events](#aggregates-and-domain-events)
  - [The command pipeline](#the-command-pipeline)
  - [The outbox pattern](#the-outbox-pattern)
  - [RabbitMQ transport](#rabbitmq-transport)
  - [Projections (read-model consumers)](#projections-read-model-consumers)
  - [Process managers](#process-managers)
  - [What is and isn't event sourcing here](#what-is-and-isnt-event-sourcing-here)
- [End-to-end example: creating a language](#end-to-end-example-creating-a-language)
- [Adding a new feature](#adding-a-new-feature)
- [Operational notes and limitations](#operational-notes-and-limitations)

---

## Overview

The system separates **writes** from **reads**:

- **Writes** go through a command bus, execute a domain handler, mutate the write database, and record domain events.
- **Domain events** are persisted transactionally in an `events` outbox table and later published to RabbitMQ.
- **Reads** are served from a separate read database, kept up to date by consumers that project events into denormalized tables.

This gives a clean separation of concerns, a testable domain model, and a reliable event-delivery mechanism that does not lose events if the broker is temporarily unavailable.

---

## Repository layout

```text
.
├── apps/
│   └── Translations/                     # The Translations web application (API + workers)
│       ├── Program.cs                    # Composition root: DbContexts, RabbitMQ, bootstrap
│       ├── appsettings.json              # Connection strings
│       └── src/
│           ├── Domain/                   # Domain model + commands (write side)
│           │   └── Language/
│           │       ├── Command/          # CreateLanguage, EditLanguage, RemoveLanguage
│           │       └── Model/            # Language aggregate, events, repository contract
│           ├── Projection/               # Read side: queries + projection models
│           │   └── Language/
│           │       ├── Model/            # ILanguageView, LanguageProjection
│           │       └── Query/            # ListLanguagesQuery + handler
│           └── Infrastructure/           # Adapters: EF Core, controllers, consumers, process managers
│               ├── Delivery/Bootstrap.cs # Registers commands, queries, consumers, process managers
│               ├── Domain/               # Write API controller + EF repositories
│               ├── Projection/           # Read API controller + RabbitMQ consumer + read view
│               ├── Persistence/          # Write/read DbContexts, DTOs, table mappings
│               └── ProcessManagers/      # In-process event reactions
├── packages/
│   ├── Cqrs/                             # Reusable CQRS + event-sourcing infrastructure
│   │   ├── Core/
│   │   │   ├── Domain/                   # Command, ICommandBus, ICommandHandler, validators
│   │   │   ├── Projection/               # Query, IQueryHandler, SyncQueryBus
│   │   │   └── Infrastructure/           # Middleware pipeline, bootstrap, logger
│   │   └── EventSourcing/
│   │       ├── Domain/                   # AggregateRoot, DomainEvent, IEventBus, InMemoryEventBus
│   │       └── Infrastructure/           # Outbox, OutboxRelay, RabbitConsumer, process managers
│   └── EntityFramework/                  # Shared EF Core / Npgsql package
├── docker/
│   └── init/                             # SQL run on first Postgres start (databases + tables)
├── docker-compose.yml                    # Postgres 17 + RabbitMQ 4
├── local-feed/                           # Local NuGet feed with packaged Cqrs/EF packages
├── BackendMonorepo.slnx                  # Solution file
├── Directory.Build.props                 # Shared build settings (net10.0, nullable, analyzers)
└── global.json                           # Pinned .NET SDK
```

---

## Technology stack

| Concern            | Choice                                             |
| ------------------ | -------------------------------------------------- |
| Runtime            | .NET 10 (`net10.0`, SDK `10.0.301`)                |
| Web API            | ASP.NET Core controllers                           |
| Persistence        | EF Core 10 + Npgsql (PostgreSQL 17)                |
| Messaging          | RabbitMQ 4 (topic exchange, publisher confirms)    |
| Read model         | Separate PostgreSQL database with denormalized tables |
| Local orchestration| Docker Compose                                     |

The reusable `Cqrs` and `EntityFramework` projects are also packaged as NuGet packages (`BackendMonorepo.Cqrs`, `BackendMonorepo.EntityFramework`) and consumed from the local feed in `local-feed/`.

---

## Getting started

### Prerequisites

- .NET SDK **10.0.301** or a compatible later feature band (see `global.json`)
- Docker + Docker Compose

### 1. Start infrastructure

```bash
docker compose up -d
```

This starts:

- PostgreSQL on `localhost:5435` (databases `translations_write` and `translations_read`, tables created by `docker/init/*.sql`)
- RabbitMQ on `localhost:5672`, management UI on <http://localhost:15672> (`guest` / `guest`)

### 2. Run the application

```bash
dotnet restore
dotnet run --project apps/Translations
```

The API starts on the URL printed by ASP.NET Core (typically `http://localhost:5000` / `https://localhost:5001`, or a random port under `dotnet run`).

### 3. Try it

```bash
# Create a language
curl -X POST http://localhost:5000/language/create-language \
  -H 'Content-Type: application/json' \
  -d '{"id":"11111111-1111-1111-1111-111111111111","code":"fr_FR","flag":"🇫🇷"}'

# Read the projection (eventually consistent)
curl http://localhost:5000/languages
```

The write returns immediately (`202 Accepted`). The read model is updated asynchronously once the outbox relay publishes the event and the projection consumer processes it.

> **Working on the packages:** `apps/Translations` references the packaged `0.0.1` versions from `local-feed/`. If you change `packages/Cqrs` or `packages/EntityFramework`, rebuild and repack them into `local-feed/` before running the app.

---

## HTTP API

### Write side — `LanguageController`

| Method | Route                        | Body                          | Description            |
| ------ | ---------------------------- | ----------------------------- | ---------------------- |
| `POST` | `/language/create-language`  | `{ id, code, flag }`          | Dispatch `CreateLanguageCommand` |
| `POST` | `/language/edit-language`    | `{ id, flag }`                | Dispatch `EditLanguageCommand`   |
| `POST` | `/language/remove-language`  | `{ id }`                      | Dispatch `RemoveLanguageCommand` |

All write endpoints return `202 Accepted` after the command completes on the write side.

### Read side — `LanguagesController`

| Method | Route       | Description                                  |
| ------ | ----------- | -------------------------------------------- |
| `GET`  | `/languages`| Returns the projected list of `{ code, flag }` |

---

## Architecture

### CQRS

**Command Query Responsibility Segregation** means commands (state changes) and queries (state reads) use different models, paths, and storage.

In this project:

| Aspect         | Commands                              | Queries                                  |
| -------------- | ------------------------------------- | ---------------------------------------- |
| Entry point    | `LanguageController`                  | `LanguagesController`                    |
| Bus            | `ICommandBus` (`SyncCommandBus`)      | `IQueryBus` (`SyncQueryBus`)             |
| Handler        | `ICommandHandler<TCommand>`           | `IQueryHandler<TQuery, TResult>`         |
| Model          | `Language` aggregate + `LanguageDto`  | `LanguageProjection` / `TranslationReadDto` |
| Database       | `translations_write`                  | `translations_read`                      |
| DbContext      | `TranslationsWriteDbContext`          | `TranslationsReadDbContext`              |
| Side effects   | Persists state + records events       | Read-only, no tracking                   |

Both buses are registered through a fluent `Bootstrap` API (`apps/Translations/src/Infrastructure/Delivery/Bootstrap.cs`):

```csharp
new BaseBootstrap(new BootstrapArgs(
        Services: services,
        Logger: new ConsoleLogger(),
        EventDbContext: sp => sp.GetRequiredService<TranslationsWriteDbContext>()))
    .Query<ListLanguagesQuery, List<LanguageProjection>, ListLanguagesHandler>(
        deps => deps.AddScoped<ILanguageView, EntityFrameworkLanguageView>())
    .Command<CreateLanguageCommand, CreateLanguageCommandHandler>(
        deps => deps.AddScoped<ILanguageRepository, EntityFrameworkLanguages>())
    // ...
    .ProcessManager<LanguageCreated, ConsoleWhenLanguageCreated>()
    .Consumer<LanguageConsumer>()
    .WithOutboxRelay()
    .Build();
```

### Write side: commands

A command is a plain data object describing an intent:

```csharp
public class CreateLanguageCommand : Command
{
    public required Guid AggregateId { get; init; }
    public required string Code { get; init; }
    public required string Flag { get; init; }

    public override string CommandName => "create_language";
}
```

Its handler loads/creates the aggregate, mutates it, and persists it through a repository:

```csharp
public class CreateLanguageCommandHandler(ILanguageRepository repository)
    : ICommandHandler<CreateLanguageCommand>
{
    public async Task Execute(CreateLanguageCommand command)
    {
        var language = Language.Create(command.AggregateId, command.Code, command.Flag);
        await repository.CreateLanguage(language);
    }
}
```

The repository adapter (`EntityFrameworkLanguages`) maps the aggregate to an EF Core DTO, adds/updates/removes it, and publishes the aggregate's recorded domain events to the `IEventBus`:

```csharp
public async Task Create(DomainLanguage language)
{
    writeDbContext.Languages.Add(ToRequest(language));
    await eventBus.Publish([.. language.PullDomainEvents()]);
}
```

### Read side: queries and projections

Queries never touch the write model. A query handler delegates to a read-side view:

```csharp
public class ListLanguagesHandler(ILanguageView view)
    : IQueryHandler<ListLanguagesQuery, List<LanguageProjection>>
{
    public Task<List<LanguageProjection>> Execute(ListLanguagesQuery query)
        => view.ListLanguages();
}
```

The view reads from `translations_read`, a denormalized table designed for the UI:

```sql
CREATE TABLE translations (
  app_id UUID NOT NULL,
  app_code varchar(10) NOT NULL,
  app_name varchar(255) NOT NULL,
  app_icon varchar(255),
  language_id UUID NOT NULL,
  language_code varchar(10) NOT NULL,
  language_flag varchar(20),
  translations jsonb NOT NULL DEFAULT '{}'::jsonb,
  PRIMARY KEY (app_code, language_code)
);
```

---

## Event sourcing and event-driven flow

### Aggregates and domain events

`Language` is an aggregate root. State changes are expressed as domain events recorded by the aggregate:

```csharp
public class Language(Guid languageId, string code, string flag) : AggregateRoot(languageId)
{
    public string Code { get; private set; } = code;
    public string Flag { get; private set; } = flag;

    public static Language Create(Guid languageId, string code, string flag)
    {
        var language = new Language(languageId, code, flag);
        language.Record(new LanguageCreated { AggregateId = languageId, Code = code, Flag = flag });
        return language;
    }

    public void Edit(string? newFlag)
    {
        ArgumentException.ThrowIfNullOrEmpty(newFlag);
        Flag = newFlag;
        Record(new LanguageEdited { AggregateId = AggregateId, Flag = Flag });
    }

    public void Remove() => Record(new LanguageRemoved { AggregateId = AggregateId });
}
```

`AggregateRoot` buffers events in memory:

```csharp
public class AggregateRoot(Guid aggregateId) : IAggregateRoot
{
    public Guid AggregateId { get; protected set; } = aggregateId;
    private readonly List<DomainEvent> _domainEvents = [];

    public void Record(DomainEvent @event) => _domainEvents.Add(@event);

    public IReadOnlyCollection<DomainEvent> PullDomainEvents()
    {
        var events = _domainEvents.ToList();
        _domainEvents.Clear();
        return events;
    }
}
```

Every `DomainEvent` carries an `EventId`, an `OccurredAt` timestamp, and a stable `EventName` used as the RabbitMQ routing key:

```csharp
public class LanguageCreated : DomainEvent
{
    public required Guid AggregateId { get; init; }
    public required string Code { get; init; }
    public required string Flag { get; init; }

    public override string EventName => "language_created";
}
```

### The command pipeline

`SyncCommandBus` builds a middleware pipeline (each middleware wraps the next). When `Dispatch` is called, execution flows through:

```text
LoggingMiddleware
  └─ CommandValidatorMiddleware        (runs ICommandValidator<TCommand> if registered)
      └─ ProcessManagerPublishingMiddleware
          └─ UnitOfWorkMiddleware       (SaveChanges after inner middleware)
              └─ OutboxEventsMiddleware (appends recorded events to the outbox)
                  └─ CommandHandlingMiddleware (resolves and executes the handler)
```

Key details:

1. The handler mutates write state and publishes events to `InMemoryEventBus`, which writes them to the scoped `DomainEventRecorder`.
2. `OutboxEventsMiddleware` converts recorded events into `OutboxMessageDto` rows and adds them to the **same** `DbContext`.
3. `UnitOfWorkMiddleware` calls `SaveChangesAsync`, committing the write-model change and the outbox rows in **one transaction**.
4. `ProcessManagerPublishingMiddleware` then dispatches the recorded events to in-process process managers.

This ordering is what makes the outbox reliable: an event can never be published without its state change, and vice versa.

### The outbox pattern

The `events` table acts as the transactional outbox:

```sql
CREATE TABLE events (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  event_name varchar(255) NOT NULL,
  event_type varchar(255) NOT NULL,
  occurred_on timestamptz NOT NULL,
  processed_on timestamptz,
  payload jsonb NOT NULL DEFAULT '{}'::jsonb,
  error text
);
```

`OutboxRelay` is a `BackgroundService` that:

1. Opens a DI scope and queries up to 100 rows where `processed_on IS NULL`, ordered by `occurred_on`.
2. Publishes each event to the durable topic exchange `domain-events`, using `event_name` as the routing key and the JSON payload as the body.
3. Waits for publisher confirms.
4. Marks only the confirmed rows as processed with `processed_on = now()`.

If PostgreSQL or RabbitMQ is unavailable, events remain unprocessed and are retried, so nothing is lost.

### RabbitMQ transport

```text
Write DB transaction
  ├─ languages table        (current state)
  └─ events table           (outbox rows, processed_on = NULL)
          │
          │  OutboxRelay (background service)
          ▼
  exchange: "domain-events" (topic, durable)
          │  routing key: event_name, e.g. "language_created"
          ▼
  queue: "projection.languages"
          │
          │  LanguageConsumer
          ▼
  Read DB: translations table (projection)
```

- The exchange is declared idempotently by both the relay and consumers.
- Messages are persistent and carry a `MessageId` for deduplication.
- Delivery is **at-least-once**; consumers must be idempotent.

### Projections (read-model consumers)

`RabbitConsumer` is a reusable `BackgroundService` base class. A concrete consumer declares:

- the queue name,
- the event types it subscribes to,
- a `Handle` method that updates the read model.

```csharp
public class LanguageConsumer(IServiceScopeFactory s, IConnection c) : RabbitConsumer(s, c)
{
    protected override string QueueName => "projection.languages";
    protected override Type[] SubscribedTo => [typeof(LanguageCreated)];

    protected override async Task Handle(string eventName, string payload, IServiceProvider sp, CancellationToken ct)
    {
        TranslationsReadDbContext readDb = sp.GetRequiredService<TranslationsReadDbContext>();
        // Deserialize LanguageCreated, check existence, insert into the read table.
    }
}
```

The current `LanguageConsumer` only projects `LanguageCreated`. Edits and removals are recorded in the outbox but are **not yet projected** — see [limitations](#operational-notes-and-limitations).

### Process managers

Process managers are **synchronous, in-process reactions** to domain events, executed inside the command pipeline after the unit of work. They are useful for side effects that should happen immediately and are not part of the read-model projection (logging, sending a notification, starting a saga, etc.).

```csharp
public class ConsoleWhenLanguageCreated : IProcessManager<LanguageCreated>
{
    public Task Process(LanguageCreated domainEvent)
    {
        Console.WriteLine($"{domainEvent} Evento creado");
        return Task.CompletedTask;
    }
}
```

They are registered fluently with `.ProcessManager<LanguageCreated, ConsoleWhenLanguageCreated>()` and resolved through `ProcessManagerBus`. Unlike RabbitMQ consumers, process managers are not durable: if the process crashes after `SaveChanges` but before the process manager runs, that reaction is lost. Durable reactions belong in the outbox/consumer path.

### What is and isn't event sourcing here

This project applies **event-sourcing principles**, but it is not a pure event store:

**What it does:**

- Models state changes as immutable domain events (`LanguageCreated`, `LanguageEdited`, `LanguageRemoved`).
- Records those events on the aggregate rather than mutating state ad hoc.
- Persists events transactionally with the write model (outbox).
- Publishes events to build independent read models.
- Supports in-process reactions via process managers.

**What it does not do (yet):**

- It does **not** rebuild aggregates by replaying an event stream. The write database stores the current state in normalized tables (`languages`, `apps`, …) alongside the outbox.
- There is no aggregate snapshot/rehydration mechanism and no versioning of streams.
- The `events` table is an **outbox**, not the source of truth for aggregate state.

In short: this is an **event-driven CQRS system with an outbox**, using domain events and projections, rather than a full event-sourced system where the event log is the authoritative state.

---

## End-to-end example: creating a language

1. `POST /language/create-language` dispatches a `CreateLanguageCommand`.
2. The command pipeline validates and executes `CreateLanguageCommandHandler`.
3. The handler calls `Language.Create(...)`, which records a `LanguageCreated` event.
4. `EntityFrameworkLanguages.Create` adds a `LanguageDto` to `TranslationsWriteDbContext` and publishes the event to the in-memory bus.
5. `OutboxEventsMiddleware` appends a row to `events`; `UnitOfWorkMiddleware` commits the language and the outbox row in one transaction.
6. `ProcessManagerPublishingMiddleware` invokes `ConsoleWhenLanguageCreated`.
7. The API returns `202 Accepted`.
8. `OutboxRelay` picks up the pending event, publishes it to the `domain-events` exchange with routing key `language_created`, and marks it processed.
9. `LanguageConsumer` receives the message, deserializes `LanguageCreated`, and upserts a row in `translations_read.translations`.
10. `GET /languages` now returns the new language.

---

## Adding a new feature

A typical new write/read feature follows this shape:

1. **Domain**
   - Add the aggregate and events under `src/Domain/<Area>/Model`.
   - Add a command + handler under `src/Domain/<Area>/Command/<Action>`.
   - Add/update the repository contract (`I<Area>Repository`).
2. **Persistence**
   - Add write DTOs and EF mappings under `src/Infrastructure/Persistence`.
   - Add any new tables to `docker/init/*.sql` (there are no EF migrations in this repo).
3. **Write adapter + API**
   - Implement the repository in `src/Infrastructure/Domain/<Area>/Model`.
   - Add the controller under `src/Infrastructure/Domain/<Area>/Api`.
4. **Read model**
   - Add a projection model, view contract, and query handler under `src/Projection/<Area>`.
   - Implement the view under `src/Infrastructure/Projection/<Area>/Model`.
   - Add a read controller under `src/Infrastructure/Projection/<Area>/Api`.
5. **Consumers / process managers**
   - Add a `RabbitConsumer` subclass for the events the read model needs.
   - Add any synchronous process managers under `src/Infrastructure/ProcessManagers`.
6. **Registration**
   - Register everything in `src/Infrastructure/Delivery/Bootstrap.cs` with `.Command`, `.Query`, `.Consumer`, `.ProcessManager`, `.WithOutboxRelay`.

If you add a new event type, make sure its `EventName` routing key is unique and stable — consumers bind queues to it.

---

## Operational notes and limitations

- **Single outbox relay assumed.** `OutboxRelay` reads pending rows with plain LINQ and does not claim/lock them. Running more than one relay instance would publish duplicates. Scale by keeping one active relay (single replica or an advisory lock), or implement an optimistic claim.
- **At-least-once delivery.** Consumers must be idempotent. `LanguageConsumer` guards inserts with an existence check; extend this pattern for new projections.
- **Process managers are not durable.** They run in-process after `SaveChanges`; a crash between commit and reaction loses the reaction. Use outbox consumers for anything that must survive.
- **Projection coverage is partial.** Only `LanguageCreated` is projected today. `LanguageEdited` and `LanguageRemoved` are published but not handled by `LanguageConsumer`.
- **Schema is managed by SQL scripts.** `docker/init/*.sql` runs only when the Postgres volume is first created. There are no EF Core migrations; reset the volume (`docker compose down -v`) to re-run the scripts.
- **Read model is eventually consistent.** A write returning `202` does not mean `GET /languages` already reflects it.
- **No authentication/authorization** is configured on the API.
- **Secrets are development defaults.** Connection strings and RabbitMQ credentials in `appsettings.json` / `docker-compose.yml` are for local development only.
