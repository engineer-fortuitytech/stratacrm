# ADR 0001: API-first modular monolith

- Status: Accepted for Phase 1
- Date: 2026-08-29

## Context

Strata CRM needs a broad B2B CRM capability set but begins with a small delivery team. Premature service distribution would multiply deployment, data consistency, tracing, and local-development costs.

## Decision

Build an API-first modular monolith on .NET 10 with separate API and worker processes, an Angular 22+ UI, PostgreSQL, and Azure Blob Storage. Enforce inward code dependencies and module-owned data. Use a transactional outbox for asynchronous side effects.

The checked-in OpenAPI document is the product contract. The Angular client is generated from it. Provider integrations live behind application ports. Azure resources use managed identities wherever the service supports them.

## Consequences

- One deployable backend codebase and one database reduce initial operating cost.
- Explicit boundaries make behavior testable and allow later extraction.
- Cross-module behavior must use use cases or events rather than table access.
- The API contract and generated client must be kept in sync by CI.
- Outbox processing introduces a worker and eventual consistency for external side effects.

## Revisit when

A module has independently measured scaling, availability, compliance, deployment-cadence, or team-ownership requirements that the modular monolith cannot meet economically.
