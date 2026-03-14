# Architecture Overview

## Design Summary
The solution uses four production assemblies and two test assemblies:

- `Api`: HTTP endpoints and composition root.
- `Application`: CQRS requests, handlers, DTOs, validation, and persistence ports.
- `Domain`: aggregate behavior and business invariants.
- `Infrastructure`: EF Core, PostgreSQL, and adapter implementations.
- `Tests.Unit`: domain and application tests.
- `Tests.Architecture`: architecture rules with `ArchUnitNET`.

## Architectural Decisions
- Keep persistence abstractions in `Application`, not `Domain`.
- Keep `Domain` free from framework and persistence dependencies.
- Use separate command and query handlers without a mediator library.
- Use EF Core migrations committed to source control.
- Apply migrations on API startup to simplify evaluator setup.

## Planned API Surface
- `POST /devices`
- `GET /devices/{id}`
- `GET /devices?brand=&state=`
- `PUT /devices/{id}`
- `PATCH /devices/{id}`
- `DELETE /devices/{id}`

## Planned CQRS Flow
```mermaid
flowchart LR
    Client --> Api["API Endpoint"]
    Api --> Handler["Application Handler"]
    Handler --> Domain["Domain Aggregate"]
    Handler --> Port["Application Port"]
    Port --> Infra["Infrastructure Adapter"]
    Infra --> Db[(PostgreSQL)]
```

## Planned Container Layout
```mermaid
flowchart LR
    Developer --> Compose["docker compose"]
    Compose --> Api["device-api container"]
    Compose --> Db["postgres container"]
    Api --> Db
```

## Planned Domain Rule View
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
