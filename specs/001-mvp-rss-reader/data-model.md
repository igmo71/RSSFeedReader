# Data Model: MVP RSS reader

## Entities

### Subscription
Represents a feed subscription added by the user during the current session.

- `Url` (string) — The RSS or Atom feed URL entered by the user.
- `AddedAt` (DateTime?) — The timestamp when the subscription was added (optional for MVP).

## Validation Rules

- `Url` MUST be non-empty and non-whitespace.
- For MVP, `Url` does not require network validation or feed parsing.
- Duplicate URLs MAY be allowed in the current session.

## Relationships

- There are no entity relationships in the MVP; subscriptions are stored as a flat list.

## State Transitions

- `Empty` → `HasSubscriptions`: When the user adds the first subscription.
- `HasSubscriptions` → `HasSubscriptions`: When the user adds additional subscriptions.
