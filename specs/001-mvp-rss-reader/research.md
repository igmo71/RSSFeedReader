# Research: MVP RSS reader

## Decision

Use the existing stakeholder direction: implement the MVP as a minimal local web application with an ASP.NET Core Web API backend and a Blazor WebAssembly frontend. The MVP will focus only on in-memory subscription management (add + list) and explicitly exclude feed fetching, parsing, and persistence.

## Rationale

- The stakeholder docs already define ASP.NET Core + Blazor as the chosen stack, which supports rapid development and future extension.
- A backend API plus UI separation keeps the subscription feature maintainable and testable while minimizing implementation complexity.
- In-memory storage for MVP satisfies the requirement to keep the app lightweight and local by avoiding database setup.
- Avoiding feed fetching in MVP removes network dependencies and keeps the scope aligned with the proof-of-concept goal.

## Alternatives considered

- Console or desktop app: rejected because the stakeholder documents explicitly target a web-based UI using the selected stack.
- Full feed parsing MVP: rejected because it adds unnecessary complexity and violates the defined MVP scope.
- Using only frontend state without an API: rejected because the chosen architecture calls for a backend API and enables a clean separation of responsibilities.
