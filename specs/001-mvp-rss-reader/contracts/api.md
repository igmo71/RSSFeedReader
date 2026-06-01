# API Contract: MVP RSS reader

## Base path

`/api/subscriptions`

## Endpoints

### GET /api/subscriptions

Returns the current list of subscriptions for the current session.

Response body:

```json
[
  {
    "url": "https://example.com/feed",
    "addedAt": "2026-06-01T12:34:56Z"
  }
]
```

### POST /api/subscriptions

Adds a new feed subscription URL to the current session.

Request body:

```json
{
  "url": "https://example.com/feed"
}
```

Success response:

- `201 Created` with the created subscription object

Error response:

- `400 Bad Request` if the request body is missing the `url` field or if `url` is empty/whitespace.

### Notes

- No authentication is required for MVP.
- No feed fetching, validation, or parsing is performed during the API call.
- The subscription list is stored in memory and is cleared when the app stops.
