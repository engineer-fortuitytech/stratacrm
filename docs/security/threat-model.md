# Security and threat model

This is the Phase 1 security baseline. It must be revisited before enabling external integrations, public document sharing, or code-bearing automation.

## Protected assets

- customer/contact data and activity history;
- customer Markdown pages and documents;
- credentials, provider tokens, signing keys, and database access;
- email templates and outbound communication authority;
- workflow definitions and execution identity;
- audit, verification, and delivery records.

## Trust boundaries

1. Browser to public UI/API.
2. API/worker to PostgreSQL, Blob Storage, and Key Vault over Azure networks.
3. Worker to email, phone-verification, Slack, and other providers.
4. Untrusted uploaded content to storage and any later preview/indexing pipeline.
5. Untrusted automation definitions to an execution environment.

## Primary threats and required controls

| Threat | Phase 1 control |
| --- | --- |
| Broken object/tenant authorization | Resolve tenant from authenticated claims; enforce in every query; test cross-tenant IDs |
| Mass assignment in upsert | Explicit request DTOs and field allowlists; server-owned audit/status fields |
| Injection and XSS | Parameterized persistence; Angular escaping; sanitize Markdown/HTML with an allowlist; strict CSP |
| SSRF via URLs/templates/hooks | Deny private/link-local ranges, validate schemes, resolve/recheck DNS, provider allowlists |
| Malicious documents | Private containers, content/size limits, quarantine state, malware scanning before download/indexing |
| Secret leakage | Managed identity and Key Vault; secure parameters; log redaction; no secrets in source or images |
| Replay/duplicate side effects | Idempotency keys, transactional outbox, unique execution keys, bounded retry |
| Provider spoofing/webhooks | TLS, signature validation, timestamp/replay window, secret rotation |
| Denial of service | Request/body/page limits, timeouts, concurrency controls, rate limits, cost budgets |
| Sensitive health/errors | Liveness has no dependencies; readiness returns only status; RFC 9457 responses omit internals |

## Automation/code execution hard gate

JSON condition/action workflows are data and may run in the worker. Embedded Python or TypeScript is **not** evaluated in the API or worker process. Before code actions are enabled, provide a separately approved execution design with:

- isolated, disposable jobs using a non-root read-only image and seccomp/AppArmor-equivalent controls;
- no ambient Azure identity, filesystem, or network access; explicit short-lived capability tokens only;
- CPU, memory, process, output, and wall-clock limits;
- dependency-free or curated/signed dependencies; no runtime package installation;
- versioned immutable source, author/approver identity, hashes, and full audit history;
- egress allowlisting through a controlled broker for email/Slack actions;
- static checks plus malicious-code tests, kill switch, and per-tenant rate/cost limits.

Until those controls and abuse cases pass security review, the API must reject executable action types. Prefer a declarative expression language and predefined actions for the initial release.

## Documents and AI readiness

Store metadata and authorization state in PostgreSQL and bytes in private Blob containers. Never trust a file extension or client MIME type. Normalize names, generate storage keys, scan content, and serve downloads through authorized API operations or very short-lived user-delegation SAS tokens. Markdown and documents must be treated as untrusted prompt content during future AI processing; isolate instructions from data and record source provenance.

## Release evidence

- threat model updated for new boundaries;
- dependency and container scans have no unaccepted critical findings;
- authorization, tenant-isolation, input-limit, and upload tests pass;
- diagnostic logs contain correlation IDs but no tokens, message bodies, document contents, or customer PII;
- restore, key rotation, provider outage, and workflow kill-switch procedures are exercised before production.
