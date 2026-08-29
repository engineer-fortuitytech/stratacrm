# Architecture and module boundaries

## Phase 1 context

Strata CRM is an API-first modular monolith with independently hosted API, background worker, and Angular UI processes. The modular-monolith shape keeps operations simple while preserving seams that can be extracted only when scale or ownership justifies it.

```text
Browser -> Angular UI -> HTTPS API -> Application -> Domain
                              |             |
                              |             +-> Infrastructure ports
                              +-> PostgreSQL / Blob Storage / event outbox

Worker -> Application use cases -> PostgreSQL outbox -> external adapters
```

## Backend dependency rule

Dependencies point inward:

| Project | Owns | May depend on |
| --- | --- | --- |
| `StrataCrm.Domain` | Entities, value objects, domain rules/events | Nothing outside the BCL |
| `StrataCrm.Application` | Use cases, ports, authorization decisions, validation orchestration | Domain, Contracts |
| `StrataCrm.Contracts` | Stable API request/response/event contracts | Nothing outside the BCL |
| `StrataCrm.Infrastructure` | EF Core, PostgreSQL, Blob Storage, email/phone provider adapters | Application, Domain |
| `StrataCrm.Api` | HTTP transport, auth, OpenAPI, composition root, health | Application, Contracts, Infrastructure |
| `StrataCrm.Worker` | Background execution and composition root | Application, Infrastructure |

Domain and application code must not reference ASP.NET Core, EF Core, Azure SDKs, vendor SDKs, or presentation models. Adapters implement application-owned interfaces.

## Product modules

- **Customers**: business profile, lifecycle state, contacts, typed addresses, web links, and typed custom values.
- **Activities/Wiki**: append-oriented customer activity plus Markdown pages. Phase 1 establishes identifiers and seams; rich collaboration is later.
- **Documents**: metadata in PostgreSQL, bytes in private Blob containers, and short-lived authorized access through the API.
- **Templates/Communications**: versioned HTML email templates and delivery records; outbound sends are asynchronous.
- **Verification**: provider-neutral email/phone verification requests and results.
- **Automation**: versioned trigger/condition/action definitions and execution history. Arbitrary user code is isolated and disabled until its security design is approved.

Modules own their tables and expose behavior through application use cases—not cross-module repository access. A shared PostgreSQL server is acceptable, but table ownership and migrations remain explicit.

## Request and event flow

1. The API authenticates, authorizes, validates the HTTP contract, and sends a use-case request.
2. The application layer loads aggregates through ports and applies domain behavior.
3. Infrastructure commits state and an outbox record atomically.
4. The worker leases outbox records, executes idempotent adapters, and records an outcome.
5. Correlation and causation identifiers flow through HTTP, logs, outbox messages, and provider calls.

External calls are never made inside the database transaction. Consumers and provider adapters require idempotency keys and bounded retries with jitter.

## Data and tenancy

Every business row is scoped by `tenant_id`, even while Phase 1 operates as a single tenant. Tenant context comes from trusted authentication claims, never a client-selectable header. Customer identifiers are opaque UUIDs; external keys are unique only within a tenant.

Use optimistic concurrency (`ETag`/row version) for customer updates. Deletion is soft by default for customer records and must preserve an audit record. Database migrations run as an explicit deployment step, not opportunistically on application startup.

## API conventions

- Prefix versioned routes with `/api/v1` and publish OpenAPI 3.1.
- Use `application/problem+json` for errors and a stable machine-readable `type`/`code`.
- `PUT /customers/{customerId}` is the idempotent upsert. `POST /customers` creates a server-identified customer.
- Accept an `Idempotency-Key` on non-idempotent commands that may be retried.
- Paginate collections with opaque continuation tokens; impose maximum page sizes.
- Keep `/health/live` dependency-free; `/health/ready` checks required dependencies with tight timeouts and no sensitive detail.

See [ADR 0001](adr/0001-modular-monolith.md) and [API-first delivery](api-first.md).
