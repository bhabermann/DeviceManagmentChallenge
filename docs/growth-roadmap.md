# Growth Roadmap

## Purpose
This document lists the most valuable improvements to continue evolving the project beyond the current tactical DDD + CQRS baseline. The items are grouped by capability area and ordered roughly by architectural impact.

## Current Baseline
- Minimal API with command/query separation
- Tactical DDD aggregate for `Device`
- PostgreSQL + EF Core persistence
- Optimistic concurrency on writes
- Architecture, unit, and PostgreSQL-backed integration tests
- API transport contracts decoupled from domain types

## Near-Term Improvements

### 1. Authentication And Authorization
- Add authentication with JWT bearer tokens or OpenID Connect.
- Introduce role- or policy-based authorization for device operations.
- Separate read/write permissions, for example `devices.read`, `devices.write`, `devices.delete`.
- Capture the caller identity for auditing and future ownership rules.

Why:
- Required for any non-demo deployment.
- Creates the foundation for multi-user workflows and auditability.

### 2. Validation At The HTTP Boundary
- Add richer request validation beyond domain invariants.
- Return field-level validation details in `ProblemDetails.Extensions`.
- Validate query parameters consistently, including supported enum values and string lengths.
- Add contract tests for malformed payloads and unsupported values.

Why:
- Keeps invalid requests out of the application layer earlier.
- Produces more precise client feedback.

### 3. Pagination, Sorting, And Filtering
- Add paging for `GET /devices`.
- Support explicit sort fields and sort direction.
- Add normalized search filters such as partial brand/name matching.
- Return pagination metadata through headers or a response envelope.

Why:
- Required once the dataset grows.
- Prevents unbounded list queries from becoming an operational problem.

### 4. Audit Trail And Change History
- Track `CreatedBy`, `UpdatedBy`, `UpdatedAt`, and optionally `DeletedAt`.
- Persist domain-relevant change history for device lifecycle operations.
- Expose audit history through dedicated read endpoints if needed.

Why:
- Useful for support, compliance, and debugging.
- Pairs naturally with authentication and authorization.

## Architecture Evolution

### 5. Domain Events Inside The Monolith
- Introduce domain events from the aggregate or application layer.
- Publish events for `DeviceCreated`, `DeviceUpdated`, and `DeviceDeleted`.
- Keep the first step in-process before moving to external messaging.

Why:
- Reduces coupling between core use cases and secondary concerns.
- Prepares the codebase for event-driven integrations.

### 6. Outbox Pattern
- Persist integration events in an outbox table within the same transaction as the write model.
- Add a background publisher to dispatch outbox messages to a broker.
- Make event publishing idempotent and observable.

Why:
- This is the correct bridge from transactional writes to reliable event delivery.
- Avoids the classic “database write succeeded, event publish failed” inconsistency.

### 7. Event-Driven Architecture
- Publish domain/integration events to Kafka, RabbitMQ, Azure Service Bus, or similar.
- Move downstream concerns to event consumers, for example search indexing, notifications, analytics, or audit projections.
- Add versioned event contracts and replay-safe consumers.

Why:
- Supports bounded-context separation and async workflows.
- Makes the system easier to scale organizationally and technically.

### 8. Physical CQRS
- Split write and read persistence models.
- Keep the transactional write model optimized for invariants and consistency.
- Build dedicated read projections optimized for query use cases.
- Optionally move reads to a separate database or schema.

Why:
- The project currently has logical CQRS, not physical CQRS.
- Separate read models become valuable once queries, scale, and reporting needs diverge from the write model.

### 9. Background Processing
- Add hosted services for projection rebuilds, outbox dispatch, retries, and cleanup jobs.
- Introduce durable job orchestration for long-running workflows.

Why:
- Required once the app starts handling async tasks and eventually consistent updates.

## Persistence And Data Model Improvements

### 10. Value Objects And Stronger Domain Modeling
- Replace primitive `string` properties with value objects where appropriate, for example `DeviceName` and `BrandName`.
- Consider replacing the enum with a richer state model if transitions become more complex.
- Centralize state-transition rules explicitly if lifecycle rules grow.

Why:
- Reduces primitive obsession.
- Makes invariants more explicit and reusable.

### 11. Repository And Unit Of Work Refinement
- Introduce an explicit unit-of-work abstraction if multiple aggregates or outbox records must be coordinated.
- Clarify repository responsibilities around tracking and rehydration.

Why:
- The current repository design is acceptable for a single aggregate, but it will become strained as workflows widen.

### 12. Soft Delete, Retention, And Archival
- Decide whether deletes should remain hard deletes.
- Add soft delete or archival strategy if retention or compliance requires it.

Why:
- Often needed once operational and legal requirements show up.

## API And Contract Evolution

### 13. API Versioning
- Introduce explicit API versioning once contracts are exposed to real clients.
- Version both HTTP endpoints and event contracts.

Why:
- Prevents accidental client breakage as the system evolves.

### 14. Idempotency For Commands
- Add idempotency keys for create and mutate operations.
- Persist command deduplication for retry-safe clients.

Why:
- Important for real distributed clients and eventual message-driven command handling.

### 15. Problem Details Standardization
- Add stable machine-readable error codes.
- Include correlation identifiers and validation details.

Why:
- Makes client integration and support workflows much easier.

## Reliability, Security, And Operations

### 16. Observability
- Add structured logging with correlation IDs.
- Add OpenTelemetry traces and metrics.
- Export health, latency, error, and queue metrics.

Why:
- Necessary once the application runs outside local/dev use.

### 17. Resilience Policies
- Add retry, timeout, and circuit-breaker policies where external dependencies are introduced.
- Tune database connection resilience explicitly.

Why:
- Important once the app depends on brokers, identity providers, or downstream services.

### 18. Secrets And Configuration Hardening
- Remove default local credentials from committed defaults for non-dev environments.
- Validate startup configuration strongly.
- Use secret stores for production deployments.

Why:
- Basic production hygiene.

### 19. CI/CD And Quality Gates
- Add pipeline stages for build, tests, architecture tests, integration tests, and container smoke tests.
- Add format/analyzer checks and dependency scanning.
- Consider mutation testing or coverage thresholds on critical areas.

Why:
- Keeps architecture and behavior from regressing as the codebase grows.

### 20. Security Hardening
- Add rate limiting and request size limits.
- Add secure headers and stricter environment separation.
- Review authorization, input handling, and event payload trust boundaries.

Why:
- Necessary before exposing the API publicly.

## Longer-Term Strategic Directions

### 21. Multi-Tenancy
- Add tenant isolation in the domain, persistence model, and API contracts.
- Decide between shared-schema, shared-database, or database-per-tenant strategies.

Why:
- Important if the product becomes SaaS or B2B multi-tenant.

### 22. Search And Projection Services
- Build specialized read projections or search indices for richer discovery.
- Add asynchronous projection rebuild tooling.

Why:
- Useful once query flexibility exceeds what the transactional schema should support.

### 23. Modular Monolith Or Service Decomposition
- Split by bounded context first inside the codebase.
- Extract services only when operational or organizational pressure justifies it.

Why:
- Avoids premature microservices while keeping a path open for future decomposition.

## Recommended Order
If the goal is to grow this project pragmatically without over-engineering it, the next best sequence is:

1. Authentication and authorization
2. Boundary validation and standardized errors
3. Pagination, sorting, and query improvements
4. Observability and CI/CD hardening
5. Domain events plus outbox
6. Event-driven integrations
7. Physical CQRS and dedicated read projections

## Notes
- Do not jump directly to distributed architecture if the domain is still small and the team is small.
- The outbox pattern is the right intermediate step before event-driven architecture.
- Physical CQRS should be introduced when read demands materially diverge from write-model needs, not just because the pattern exists.
