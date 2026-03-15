# Architecture Overview

## Viewing The Diagrams
The Mermaid blocks below render directly on GitHub/GitLab and in editors that support Mermaid-enabled Markdown preview. If your editor does not render them, paste the block into the [Mermaid Live Editor](https://mermaid.live/).

## Design Summary
The solution uses four production assemblies and three test assemblies:

- `Api`: HTTP endpoints and composition root.
- `Application`: CQRS requests, handlers, DTOs, validation, and persistence ports.
- `Domain`: aggregate behavior and business invariants.
- `Infrastructure`: EF Core, PostgreSQL, and adapter implementations.
- `Tests.Unit`: domain and application tests.
- `Tests.Integration`: PostgreSQL-backed API and repository tests through the real persistence stack.
- `Tests.Architecture`: architecture rules with `ArchUnitNET`.

## Architectural Decisions
- Keep persistence abstractions in `Application`, not `Domain`.
- Keep `Domain` free from framework and persistence dependencies.
- Use separate command and query handlers without a mediator library.
- Keep API transport contracts separate from domain types.
- Use EF Core migrations committed to source control.
- Keep startup migration execution environment-aware via configuration.
- Use optimistic concurrency on the write model.

## API Surface
- `POST /devices`
- `GET /devices/{id}`
- `GET /devices?brand=&state=`
- `PUT /devices/{id}`
- `PATCH /devices/{id}`
- `DELETE /devices/{id}`

## Container View
```mermaid
flowchart TB
    Client["Client / Evaluator"] --> Api["ASP.NET Core API"]
    Api --> App["Application Layer"]
    App --> Domain["Domain Layer"]
    App --> Ports["Read/Write Ports"]
    Ports --> Infra["Infrastructure Layer"]
    Infra --> Db[(PostgreSQL)]
```

## CQRS Flow
```mermaid
flowchart LR
    Client --> Api["API Endpoint"]
    Api --> Handler["Application Handler"]
    Handler --> Domain["Domain Aggregate"]
    Handler --> Port["Application Port"]
    Port --> Infra["Infrastructure Adapter"]
    Infra --> Db[(PostgreSQL)]
```

## Command And Query Separation
```mermaid
flowchart TD
    Command["Command Endpoint"] --> CommandHandler["Command Handler"]
    CommandHandler --> Aggregate["Device Aggregate"]
    CommandHandler --> WritePort["IDeviceWriteRepository"]
    WritePort --> WriteAdapter["EF Core Write Repository"]
    WriteAdapter --> Db[(PostgreSQL)]

    Query["Query Endpoint"] --> QueryHandler["Query Handler"]
    QueryHandler --> ReadPort["IDeviceReadRepository"]
    ReadPort --> ReadAdapter["EF Core Read Repository"]
    ReadAdapter --> Db
```

## Domain Rule View
```mermaid
stateDiagram-v2
    [*] --> Available
    Available --> InUse
    Available --> Inactive
    Inactive --> Available
    Inactive --> InUse
    InUse --> Available
    InUse --> Inactive

    note right of InUse
      Name and Brand cannot change
      Device cannot be deleted
    end note
```

## Request Lifecycle
```mermaid
sequenceDiagram
    participant Client
    participant Api as API
    participant App as Application Handler
    participant Domain as Device Aggregate
    participant Infra as Infrastructure
    participant Db as PostgreSQL

    Client->>Api: HTTP request
    Api->>App: Command / Query
    App->>Domain: Enforce business rules
    App->>Infra: Read or write through port
    Infra->>Db: SQL via EF Core
    Db-->>Infra: Result
    Infra-->>App: Mapped entity / projection
    App-->>Api: DTO
    Api-->>Client: HTTP response
```

## Enforced Architecture Rules
- `Domain` does not depend on `Application`, `Infrastructure`, or `Api`.
- `Domain` does not define repository abstractions.
- `Application` does not depend on `Api` or `Infrastructure`.
- `Api` does not depend on infrastructure persistence types directly.
- API contract types do not depend on `Application`, `Domain`, or `Infrastructure`.
- Command handlers live under `.Commands.`
- Query handlers live under `.Queries.`
