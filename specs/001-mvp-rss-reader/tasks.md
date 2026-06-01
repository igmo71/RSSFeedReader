# Tasks: MVP RSS reader

**Input**: Design documents from `/specs/001-mvp-rss-reader/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Create the ASP.NET Core backend and Blazor WebAssembly frontend structure for the MVP.

- [ ] T001 Create the backend project scaffold in `backend/RSSFeedReader.Api/`
- [ ] T002 Create the frontend project scaffold in `frontend/RSSFeedReader.UI/`
- [ ] T003 [P] Add solution/project configuration and restore NuGet packages in `backend/RSSFeedReader.Api/` and `frontend/RSSFeedReader.UI/`
- [ ] T004 [P] Add the task plan file `specs/001-mvp-rss-reader/tasks.md` and verify `specs/001-mvp-rss-reader/` design docs exist

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Implement shared backend storage and frontend API wiring required by both user stories.

- [ ] T005 Create the `Subscription` model in `backend/RSSFeedReader.Api/Models/Subscription.cs`
- [ ] T006 Implement an in-memory `SubscriptionStore` service in `backend/RSSFeedReader.Api/Services/SubscriptionStore.cs`
- [ ] T007 Configure backend API routing and dependency injection in `backend/RSSFeedReader.Api/Program.cs`
- [ ] T008 Configure the frontend HTTP client base address in `frontend/RSSFeedReader.UI/Program.cs`
- [ ] T009 [P] Create `frontend/RSSFeedReader.UI/Services/SubscriptionService.cs` to call backend subscription endpoints

**Checkpoint**: Foundation ready - user story implementation can now begin.

---

## Phase 3: User Story 1 - Add a feed subscription (Priority: P1) 🎯 MVP

**Goal**: Allow a user to submit a feed URL and add it to the current session's subscription list.

**Independent Test**: Add a URL through the UI and confirm it appears in the list immediately.

- [ ] T010 [US1] Implement the POST `/api/subscriptions` endpoint in `backend/RSSFeedReader.Api/Controllers/SubscriptionsController.cs`
- [ ] T011 [US1] Add backend request validation for blank or whitespace `url` values in `backend/RSSFeedReader.Api/Controllers/SubscriptionsController.cs`
- [ ] T012 [US1] Create the subscription input form in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [ ] T013 [US1] Implement the add-subscription handler and POST call in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [ ] T014 [US1] Add frontend blank-input prevention and user feedback in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`

**Checkpoint**: User Story 1 should be fully functional and testable independently.

---

## Phase 4: User Story 2 - View the current subscription list (Priority: P2)

**Goal**: Display the current session's subscription list and show an empty-state when none exist.

**Independent Test**: Verify the current list is shown and the empty-state is displayed when the list is empty.

- [ ] T015 [US2] Implement the GET `/api/subscriptions` endpoint in `backend/RSSFeedReader.Api/Controllers/SubscriptionsController.cs`
- [ ] T016 [US2] Implement subscription list retrieval in `frontend/RSSFeedReader.UI/Services/SubscriptionService.cs`
- [ ] T017 [US2] Render the current subscription list in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [ ] T018 [US2] Implement an empty-state message when no subscriptions exist in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [ ] T019 [US2] Verify current-session list refresh behavior in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`

**Checkpoint**: User Story 2 should be independently functional after the foundational phase.

---

## Phase 5: Polish & Cross-Cutting Concerns

**Purpose**: Finalize local development setup and ensure the feature implementation is documented for handoff.

- [ ] T020 [P] Update `specs/001-mvp-rss-reader/quickstart.md` with backend/frontend run commands and validation steps
- [ ] T021 [P] Review and clean up `backend/RSSFeedReader.Api/Program.cs` and `frontend/RSSFeedReader.UI/Program.cs` startup configuration for local development
- [ ] T022 [P] Confirm `backend/RSSFeedReader.Api` and `frontend/RSSFeedReader.UI` launch settings are aligned with `frontend/RSSFeedReader.UI/wwwroot/appsettings.json`

---

## Dependencies & Execution Order

- **Phase 1** can start immediately and provides the project skeleton.
- **Phase 2** blocks user stories until backend storage and API wiring are complete.
- **Phase 3** depends on Phase 2 and focuses on adding subscriptions.
- **Phase 4** depends on Phase 2 and focuses on viewing subscriptions.
- **Phase 5** can run in parallel as final cleanup once the backend and frontend are implemented.

## Parallel Opportunities

- Setup tasks `T003` and `T004` can run in parallel.
- Foundational task `T009` is parallelizable with `T005` and `T007` once project scaffolds exist.
- Polish tasks `T020`, `T021`, and `T022` can run in parallel.

## Implementation Strategy

- Start with project scaffolding and restore packages.
- Implement shared backend store and frontend API wiring.
- Deliver User Story 1 first to establish add-subscription flow.
- Then deliver User Story 2 to show the current list and empty state.
- Finish with local startup cleanup and quickstart validation.
