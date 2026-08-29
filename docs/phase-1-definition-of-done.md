# Phase 1 definition of done

Phase 1 is complete only when the walking skeleton is demonstrable from UI through API and PostgreSQL and can be repeatably deployed to an isolated Azure development environment.

## Product/API

- Canonical OpenAPI contract is reviewed and lint-clean.
- The versioned API foundation exposes runtime metadata, consistent Problem Details, and correlation identifiers.
- Entra token validation, role policies, and identity-derived tenant/workspace context are covered by authorization tests.
- PostgreSQL migrations and the transactional outbox run locally and through an explicit deployment job.
- API exposes dependency-free liveness and dependency-aware readiness.

## UI

- Angular provides a responsive, keyboard-accessible application shell, navigation, auth states, error handling, and lazy feature routes.
- The status route displays API and PostgreSQL availability without leaking dependency details.
- Runtime API configuration and the generated client work locally and in Azure without rebuilding the bundle.

## Quality and operations

- Unit/integration tests and production builds pass in CI.
- OpenAPI lint and generated-client drift checks pass.
- Postman smoke collection passes against local and deployed APIs.
- Health/status page reports API readiness without exposing sensitive dependency detail.
- Logs include trace/correlation IDs and exclude secrets and customer content.
- Bicep validation succeeds; once subscription inputs are approved, `azd up` provisions an isolated development environment and smoke tests pass.
- Repository contains no credentials or exported customer data.

## Product Owner acceptance

A Product Owner can open the Angular shell and status page, call the authenticated versioned API through the generated client, and review correlation, health, persistence/outbox, CI, and deployment evidence. Deferred Azure, Entra, tenant-isolation, and production-hardening decisions are recorded. Customer CRUD remains the Phase 2 acceptance slice.
