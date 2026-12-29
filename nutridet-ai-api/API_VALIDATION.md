# API validation contract

All controllers use the global `ApiValidationFilter` and `ApiExceptionMiddleware`.

## Validation error

```json
{
  "code": "validation_failed",
  "message": "Request validation failed.",
  "traceId": "00-...",
  "details": {
    "Decision": ["Decision must be either 'confirm' or 'reject'."]
  }
}
```

## Nutrition confirmation

- `decision` is required and must be `confirm` or `reject`.
- `nutrition` is required when `decision = confirm`.
- Nutrition values cannot be negative.
- Only the owner of a `needs_confirmation` scan may confirm/reject it.

## Upload

- File is required.
- Maximum size is 10 MB.
- Allowed media types are JPEG, PNG and WEBP.

## Pagination

- Page defaults to 1.
- Page size defaults to 10.
- Page size is capped at 100.

## Error mapping

- `400`: validation or invalid argument.
- `401`: missing/invalid authentication.
- `404`: resource not found for current user.
- `422`: valid request that cannot be processed in current state.
- `500`: unexpected server error; response includes a trace ID, not stack details.
