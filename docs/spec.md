# Device API Specification

## Source
This specification is derived from the provided backend challenge PDF.

## Problem Statement
Build a REST API to persist and manage device resources using `.NET 10` and the latest available C# language features. The API must be backed by a real database, documented, tested, and containerized.

## Device Model
- `Id`
- `Name`
- `Brand`
- `State`
- `CreatedAt`

## Supported Operations
- Create a new device.
- Replace an existing device.
- Partially update an existing device.
- Fetch a single device by identifier.
- Fetch devices, with optional filtering by brand and state.
- Delete a single device.

## Domain Rules
- `CreatedAt` cannot be updated after creation.
- `Name` and `Brand` cannot be updated while the device state is `InUse`.
- Devices in state `InUse` cannot be deleted.

## Delivery Constraints
- Use the latest available C# version on `.NET 10`.
- Persist data in a non in-memory database; PostgreSQL is the selected database.
- The application must compile and run successfully.
- The API must be documented.
- The project must contain reasonable automated test coverage.
- The application must be containerized.
- The final deliverable must be a git repository.
- Documentation must be written in English.
- The repository must avoid references to the challenge company brand.

## Chosen Implementation Decisions
- Architecture: tactical DDD with CQRS.
- API style: minimal APIs with OpenAPI support.
- CQRS scope: logical CQRS with separate command/query handlers and repositories over the same PostgreSQL database.
- Query shape: `GET /devices` with optional `brand` and `state` query parameters.
- Update shape: both `PUT /devices/{id}` and `PATCH /devices/{id}`.
- Persistence bootstrapping: committed EF Core migrations with startup execution controlled by configuration.
- Concurrency control: optimistic concurrency on writes.
- Testing constraints: no `Moq`, no `FluentAssertions`, no `MediatR`.
- Architecture enforcement: `ArchUnitNET`.

## API Contract
### Requests
- `CreateDeviceRequest`
  - `name`: required string
  - `brand`: required string
  - `state`: required API contract enum (`Available`, `InUse`, `Inactive`)
- `ReplaceDeviceRequest`
  - `name`: required string
  - `brand`: required string
  - `state`: required API contract enum
- `PatchDeviceRequest`
  - `name`: optional string
  - `brand`: optional string
  - `state`: optional API contract enum

### Responses
- `DeviceResponse`
  - `id`
  - `name`
  - `brand`
  - `state`
  - `createdAt`

## Validation Outcomes
- Empty `name` or `brand` is rejected.
- Invalid `state` values are rejected.
- Unknown device ids produce `404 Not Found`.
- Forbidden business operations produce `409 Conflict`.
- Write concurrency conflicts produce `409 Conflict`.

## Testing Strategy
- Unit tests cover the aggregate behavior directly.
- Application tests cover handlers with hand-written fakes rather than mocking libraries.
- Integration tests cover API and repository behavior against disposable PostgreSQL.
- Architecture tests prevent layer violations and misplaced CQRS types.

## Out Of Scope For V1
- Authentication and authorization.
- Pagination and sorting.
- Soft delete and audit history beyond `CreatedAt`.
- Additional device attributes not listed in the challenge.
