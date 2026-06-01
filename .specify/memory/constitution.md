<!--
Sync Impact Report
Version change: none -> 0.1.0
Modified principles: added Security-first design; added Maintainable architecture; added Testable delivery; added MVP scope discipline; added Quality and observability
Added sections: Technology Constraints; Development Workflow
Removed sections: none
Templates requiring updates: ✅ .specify/templates/plan-template.md (alignment confirmed)
Templates requiring updates: ✅ .specify/templates/spec-template.md (alignment confirmed)
Templates requiring updates: ✅ .specify/templates/tasks-template.md (alignment confirmed)
Follow-up TODOs: none
-->

# RSS Feed Reader Constitution

## Core Principles

### I. Security-First Design
All code MUST avoid unsafe defaults and protect user data even in a prototype. Validate or sanitize user input at the API and UI boundary, avoid unnecessary third-party packages, and keep dependencies minimal so the app remains safe and easy to audit.

### II. Maintainable Architecture
The system MUST be organized into discrete layers and small modules with clear responsibilities. Prefer simple APIs, explicit configuration, and low coupling so maintenance is possible without rebuilding the app.

### III. Testable Delivery
Every feature change MUST be backed by repeatable validation. Implement unit and integration checks for API behavior, UI state, and data flow before merging, and require the build to pass on both backend and frontend code paths.

### IV. MVP Scope Discipline
Work MUST stay strictly within the MVP goal: subscription management only for the initial delivery. Do not add feed fetching, persistence, or UI polish until the core add/list subscription flow works reliably.

### V. Quality and Observability
Code MUST be clear, reviewed, and observable. Use formatting and linting consistently, document assumptions in the repository, and include runtime logging or diagnostics that help identify failures during local development.

## Technology Constraints
The project MUST use the chosen ASP.NET Core Web API + Blazor WebAssembly stack and must keep the MVP implementation minimal. For MVP, storage is in memory, no network feed fetching is required, and cross-platform compatibility for Windows/macOS/Linux is a priority.

## Development Workflow
All work MUST follow a branch-based review process with a PR that includes the feature plan, test scope, and a constitution compliance summary. Changes MUST be validated by building both backend and frontend, and any non-trivial design decision MUST be documented in the stakeholder or feature files.

## Governance
This constitution is the primary guide for development decisions in this repository. Amendments require a documented rationale, an updated constitution file, and a review step before the change is accepted.

- Use semantic versioning for constitution updates.
- Major version bumps are required for backward-incompatible governance or principle changes.
- Minor version bumps are required for added principles, new sections, or material guidance expansions.
- Patch version bumps are required for wording clarifications, typo fixes, or editorial refinements.
- Every pull request SHOULD include a statement describing how the change complies with this constitution.

**Version**: 0.1.0 | **Ratified**: 2026-06-01 | **Last Amended**: 2026-06-01
