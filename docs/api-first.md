# API-first delivery

The canonical Phase 1 contract is `docs/openapi/strata-crm.v1.yaml`. A change begins in that contract and a reviewed example before implementation.

## Change sequence

1. Update the OpenAPI document and examples.
2. Run `./scripts/Test-OpenApi.ps1`.
3. Regenerate the Angular API client using the pinned generator configured by the frontend package.
4. Implement the backend contract and contract/integration tests.
5. Run `./scripts/Invoke-Verification.ps1` and the Postman smoke collection.
6. Include compatibility and migration notes in the pull request.

## Compatibility policy

Within `/api/v1`, additions should remain backward compatible. Removing or renaming a property, narrowing an accepted value, changing nullability, changing status codes, or reinterpreting a field requires a new API version or an explicitly approved migration window.

Generated files are never hand-edited. CI lints the canonical contract, regenerates the Angular client with the pinned Orval version, and fails when `git diff --exit-code` detects drift.

## Contract tests

Backend integration tests should start the API with ephemeral PostgreSQL, obtain the emitted OpenAPI document, normalize nondeterministic fields, and compare operations/schemas to the canonical contract. Tests should also verify:

- problem details and correlation identifiers;
- supported content types and validation boundaries;
- idempotent upsert behavior;
- optimistic concurrency behavior;
- pagination limits;
- authorization and tenant isolation;
- health endpoint semantics.

Postman is a deployable smoke layer, not the primary correctness suite. Keep assertions deterministic and safe to rerun.
