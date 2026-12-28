# Tasks: Manage Feed Subscriptions

**Input**: [Design documents](./)

**Prerequisites**: plan.md (required), spec.md (required for user stories), research.md,
data-model.md, contracts/

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files and no dependencies)
- **[Story]**: User story mapped to the task (US1 or US2)
- Include exact file paths in task descriptions

## Path Conventions

- Backend: `backend/RSSFeedReader.Api/`
- Frontend: `frontend/RSSFeedReader.UI/`
- Tests: colocated or dedicated test projects under the relevant backend/frontend area

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Create the two-project MVP structure and install the selected .NET 9 foundations.

- [X] T001 Create the backend and frontend solution structure in `backend/` and `frontend/`
- [X] T002 Initialize the ASP.NET Core Web API project in `backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj`
- [X] T003 Initialize the Blazor WebAssembly project in `frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj`
- [X] T004 [P] Configure formatting and build settings at repository root and project level

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Shared API, configuration, CORS, and UI infrastructure required before any story.

- [X] T005 Configure backend launch settings and local ports in
  `backend/RSSFeedReader.Api/Properties/launchSettings.json`
- [X] T006 Configure frontend launch settings and API base address in
  `frontend/RSSFeedReader.UI/Properties/launchSettings.json` and
  `frontend/RSSFeedReader.UI/wwwroot/appsettings.json`
- [X] T007 Configure the backend CORS allowlist for the configured frontend origin in
  `backend/RSSFeedReader.Api/Program.cs`
- [X] T008 Remove Blazor template demo pages and navigation entries under
  `frontend/RSSFeedReader.UI/Pages/` and `frontend/RSSFeedReader.UI/Layout/`; verify one root route
- [X] T009 Define frontend API client configuration and typed HTTP integration in
  `frontend/RSSFeedReader.UI/Program.cs`
- [X] T010 Define the MVP subscription address model in
  `backend/RSSFeedReader.Api/Models/Subscription.cs`, implementing `data-model.md` canonical
  `Subscription.address` rules: required string, trim, absolute HTTP/HTTPS URI, host present

**Checkpoint**: Foundation ready; user story work can begin.

---

## Phase 3: User Story 1 - Add a Feed Subscription (Priority: P1) MVP

**Goal**: Allow the user to submit a valid address and add it to the in-memory session list.

**Independent Test**: Enter a valid address, submit, and verify it appears and duplicate/invalid
submissions do not change or duplicate the list.

### Implementation for User Story 1

- [X] T011 [P] [US1] Implement normalized address validation and duplicate identity for
  `data-model.md` `Subscription.address` in
  `backend/RSSFeedReader.Api/Services/SubscriptionAddressNormalizer.cs`
- [X] T012 [US1] Implement process-lifetime thread-safe in-memory subscription store in
  `backend/RSSFeedReader.Api/Services/SubscriptionStore.cs`
- [X] T013 [US1] Implement POST `/api/subscriptions` from
  `contracts/subscriptions-openapi.yaml` in `backend/RSSFeedReader.Api/Program.cs`
- [X] T014 [P] [US1] Create the subscription entry UI in
  `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [X] T015 [US1] Call the add-subscription API and surface success, invalid, and duplicate outcomes
  in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [X] T016 [US1] Configure backend dependency injection for the subscription store and normalizer
  in `backend/RSSFeedReader.Api/Program.cs`

**Checkpoint**: User Story 1 is functional and testable independently.

---

## Phase 4: User Story 2 - View Feed Subscriptions (Priority: P2)

**Goal**: Display every subscription in the current application session, including an empty state.

**Independent Test**: With no entries, verify the empty state; add entries, then verify the complete
current-session list is displayed.

### Implementation for User Story 2

- [X] T017 [P] [US2] Implement GET `/api/subscriptions` from
  `contracts/subscriptions-openapi.yaml` in `backend/RSSFeedReader.Api/Program.cs`
- [X] T018 [P] [US2] Create typed subscription list response handling in
  `frontend/RSSFeedReader.UI/Services/SubscriptionApiClient.cs`
- [X] T019 [US2] Display the current subscription list and empty state in
  `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [X] T020 [US2] Refresh the subscription view after successful add and on page load in
  `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`

**Checkpoint**: User Stories 1 and 2 are independently testable and integrated.

---

## Phase 5: Polish & Cross-Cutting Concerns

**Purpose**: Validate MVP behavior, configuration, routing, and scope boundaries.

- [ ] T021 [P] Add focused backend unit tests for address validation and normalized duplicates in
  `backend/RSSFeedReader.Api.Tests/`
- [ ] T022 [P] Add backend API integration tests for list/add, invalid, duplicate, and reset behavior
  in `backend/RSSFeedReader.Api.Tests/`
- [ ] T023 [P] Add frontend tests or executable UI checks for entry, list, empty state, and error
  outcomes in `frontend/RSSFeedReader.UI.Tests/`
- [ ] T024 Run clean build and routing/configuration checks for both projects
- [ ] T025 Run the end-to-end validation scenarios in
  `specs/001-manage-feed-subscriptions/quickstart.md`
- [ ] T026 Verify no feed fetching, parsing, persistence, removal, or deferred MVP features were
  introduced

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies; can begin immediately.
- **Foundational (Phase 2)**: Depends on Setup; blocks all user-story work.
- **User Stories (Phases 3-4)**: Depend on Foundational. US1 (P1) and US2 (P2) may proceed in
  sequence or by separate contributors once foundations exist.
- **Polish (Phase 5)**: Depends on the desired user stories.

### User Story Dependencies

- **US1**: No dependency on US2, though both share the subscription store/API foundation.
- **US2**: No dependency on US1 implementation; it depends on the shared foundation and should
  remain independently testable.

### Within Each User Story

- Store/model and validation tasks precede endpoint/UI behavior.
- Endpoint/UI work precedes integration validation.
- US1 completes before its MVP checkpoint; US2 adds independent list behavior.

## Parallel Execution Examples

### User Story 1

- T011 address normalization and T014 UI entry can proceed in parallel.
- T012 store and T013 POST endpoint require coordinated interfaces but can proceed after T010/T011.
- T021 backend tests can run in parallel once the relevant test project structure exists.

### User Story 2

- T017 GET endpoint and T018 typed frontend client can proceed in parallel.
- T019 list/empty-state UI can proceed in parallel with T017/T018.
- T020 integrates successful add with refresh after the add flow exists.

## Implementation Strategy

### MVP First (User Story 1)

1. Complete Setup and Foundational.
2. Complete US1 add behavior.
3. Stop and validate add, invalid, and duplicate scenarios independently.
4. Demo/deploy the MVP if ready.

### Incremental Delivery

1. Foundation ready.
2. Add US1 -> validate -> demo.
3. Add US2 -> validate list/empty state -> demo.
4. Run polish and quickstart validation.

## Notes

- [P] tasks have different files or independent work; they should not depend on incomplete tasks.
- US1 is the suggested MVP scope.
- Tasks cite `data-model.md` for constrained `Subscription.address` implementation.
- Verify tests fail before implementation only if a test-first workflow is selected.
