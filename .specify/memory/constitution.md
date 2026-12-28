<!--
Sync Impact Report
- Version change: 0.0.0 -> 1.0.0
- Modified principles: initial constitution placeholders -> Security by Default; Maintainable
  Architecture; Verified Code Quality; Explicit Contracts and Separation; Incremental Delivery
- Added sections: Security and Data Handling; Development Workflow and Quality Gates
- Removed sections: none
- Follow-up TODOs: RATIFICATION_DATE is unknown and remains TODO(RATIFICATION_DATE).
-->
# RSS Feed Reader Constitution

## Core Principles

### I. Security by Default
Every externally reachable or user-controlled input MUST be treated as untrusted. The ASP.NET Core
API MUST validate request data, constrain CORS to the configured frontend origins, and return
safe, non-sensitive errors. Feed URLs and later downloaded or parsed content MUST be handled
with timeouts, redirect and size limits, SSRF/network controls appropriate to deployment, and
safe display practices; HTML MUST be sanitized before rich content rendering. Secrets MUST NOT
be committed or exposed to the Blazor client. Dependencies and security-sensitive code MUST be
reviewed and updated.

### II. Maintainable Architecture
The backend and frontend MUST preserve clear responsibilities: the API owns server-side data and
operations, and the Blazor UI owns presentation and interaction. C# and Razor code MUST use
focused types and methods, consistent naming, explicit boundaries, and no duplication of core
rules across tiers. Public and shared contracts MUST be documented. Dependencies and
architectural complexity MUST be introduced only when the current MVP or an approved phase needs
them, with no unsupported speculative abstractions.

### III. Verified Code Quality
Changes MUST compile cleanly and pass applicable automated tests; warnings MUST NOT be
introduced casually, and build or test failures MUST be resolved rather than suppressed.
Business rules and API contracts MUST have focused automated tests, and integration tests MUST
cover frontend/backend communication for affected flows. Test-first work SHOULD be used where
it provides clear feedback. Readable code, deterministic behavior, appropriate logging, and
reviewable diffs are required; test doubles MUST not hide integration defects.

### IV. Explicit Contracts and Separation
Frontend/backend exchanges MUST use explicit, typed API contracts and configuration rather than
duplicated or implicit assumptions. API URLs, route names, CORS origins, and ports MUST come
from configuration and remain consistent across launch settings and application settings.
Separate MVP capabilities MUST remain isolated so subscription management does not depend on
feed fetching, parsing, persistence, or background polling before those phases are implemented.

### V. Incremental Delivery
Implementation MUST follow approved scope and phase boundaries: MVP subscription add/list behavior
before feed fetching and display, and feed fetching only after MVP acceptance. Deferred features
MUST not be implemented merely to anticipate future requirements. Each phase MUST leave the
application buildable and testable, and required cleanup or routing verification MUST precede
feature work. Complexity or scope expansion MUST be documented and approved.

## Security and Data Handling
- Keep MVP data handling to in-memory subscriptions unless persistence is explicitly approved;
  document storage lifetime and avoid claiming persistence that does not exist.
- Validate and normalize subscription inputs at the API boundary. Although MVP scope may assume
  valid URLs, future feed operations MUST validate schemes and endpoints and enforce timeouts,
  redirect, response-size, content-type, and parsing limits.
- Do not log full request bodies, credentials, secrets, or sensitive feed content. Log stable
  request and failure context sufficient to diagnose failures without sensitive data.
- CORS MUST allow only configured development or deployment frontend origins. Authentication,
  authorization, and data protection MUST be added when features or deployment introduce them;
  an MVP local-only assumption MUST NOT be presented as production security.
- Feed-derived text and links MUST be encoded or sanitized for the rendering context. Rich HTML
  MUST be sanitized and MUST NOT execute scripts or unsafe active content.

## Development Workflow and Quality Gates
- Work MUST begin from approved scope and stakeholder requirements; changes outside that scope
  require documentation and approval.
- Pull requests or equivalent reviews MUST verify requirement coverage, security-sensitive
  behavior, maintainability, test coverage appropriate to changed risk, and no unintended scope.
- A change MUST not be merged while targeted tests or builds fail. For the MVP baseline,
  verification MUST include backend startup, frontend loading, configured API connectivity,
  CORS/origin checks, routing cleanup, and the add-and-list subscription flow.
- Template demo routes or pages MUST be removed and routing/build checks completed before MVP
  UI feature implementation, following the project local-development guidance.
- Production-ready dependencies and capabilities, including persistence, background polling,
  authentication, and advanced rendering, MUST be phased in with threat, failure-mode, migration,
  and test analysis appropriate to the change.

## Governance
This constitution supersedes conflicting project practices for governed work. Amendments require
a documented proposal, stakeholder or maintainer approval, an updated migration or rollout plan
when applicable, and a synchronized version and date. The project MUST use semantic versioning:
MAJOR for incompatible governance or principle changes, MINOR for new or materially expanded
principles or sections, and PATCH for clarification or non-semantic wording changes.

Every specification, implementation plan, review, and pull request MUST verify compliance with
the Core Principles and applicable sections. Violations require an explicit rationale and
approved exception before proceeding. At minimum, reviews SHOULD check security boundaries,
contract stability, maintainability, testability, scope discipline, and configuration consistency.
Unresolved compliance concerns block merge until resolved or formally accepted.

**Version**: 1.0.0 | **Ratified**: TODO(RATIFICATION_DATE): original adoption date is unknown | **Last Amended**: 2026-12-28
