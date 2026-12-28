# Phase 0 Research

## Decision: Target the installed .NET 9 SDK

**Decision**: Use C#/.NET 9 for the ASP.NET Core Web API and Blazor WebAssembly projects.

**Rationale**: It is the SDK available in the development environment and is compatible with the
selected ASP.NET Core/Blazor architecture.

**Alternatives considered**: Another .NET version could be chosen for deployment compatibility,
but no stakeholder requirement names a version; selecting the installed SDK avoids an unnecessary
toolchain mismatch for local MVP development.

## Decision: Keep subscriptions in a process-owned in-memory collection

**Decision**: Store normalized subscription addresses in a thread-safe, process-lifetime service
collection, with no database or file persistence.

**Rationale**: The MVP and stakeholder goals explicitly call for simplest-possible in-memory
storage. A process-owned service is sufficient for one local application session and avoids
premature persistence complexity.

**Alternatives considered**: SQLite/EF Core or browser storage would add scope and persistence
that the MVP explicitly defers.

## Decision: Enforce syntax validation without network verification

**Decision**: Trim addresses, accept an absolute HTTP or HTTPS URI with a host, normalize for
comparison, and reject empty or malformed submissions. Do not fetch or verify feed content.

**Rationale**: The specification requires syntactically unusable addresses to be rejected and
duplicate detection, while stakeholder guidance says the MVP need not validate that a remote URL
is an RSS/Atom feed.

**Alternatives considered**: Fetching URLs for feed validation would violate no-feed-network MVP
scope. Accepting arbitrary strings would not satisfy unusable-address handling.

## Decision: Add explicit typed API contracts

**Decision**: Expose list and add operations using a small JSON API and document them with OpenAPI.

**Rationale**: This preserves explicit frontend/backend boundaries and is consistent with the
stakeholder ASP.NET Core + Blazor architecture.

**Alternatives considered**: UI-only state would not match stakeholder backend responsibilities;
a shared in-process library cannot represent an actual WebAssembly/backend deployment boundary.

## Decision: Configure CORS and endpoints rather than hard-coding

**Decision**: Configure the backend origin allowlist and frontend API base address consistently
through launch settings/application settings.

**Rationale**: The technical stack and constitution require explicit, consistent contracts and
configuration.

**Alternatives considered**: Broad CORS or hard-coded URLs are less maintainable and fail the
project's local setup safeguards.
