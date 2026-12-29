# API error contract

Backend errors use `ApiErrorResponse`:

```json
{
  "code": "not_found",
  "message": "The requested resource was not found.",
  "traceId": "00-...",
  "details": null
}
```

## Codes

| Code | HTTP | Meaning |
|---|---:|---|
| `invalid_argument` | 400 | Input or query is invalid |
| `unauthorized` | 401 | JWT is missing or invalid |
| `not_found` | 404 | Resource does not exist for current user |
| `invalid_operation` | 422 | Input is valid syntactically but cannot be processed |
| `internal_error` | 500 | Unexpected server error |

Do not expose stack traces, database details, API keys or raw provider responses in client errors. `traceId` is for server-side investigation.
