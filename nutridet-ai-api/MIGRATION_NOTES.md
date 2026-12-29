# Migration notes

## Scan processing metadata

`20260324010000_AddScanProcessingMetadata` adds structured AI scan metadata to `ScanImages`:

- `Status`
- `AiModel`
- `PromptVersion`
- `ParsedNutritionJson`
- `AssumptionsJson`
- `MissingFieldsJson`
- `CompletedAt`
- `FailureReason`
- expanded `ConfidenceStatus`

Existing rows receive migration default status `completed` for backward compatibility. Review/backfill them before production if their actual processing state is unknown.

The application model treats `ScanImage.OutputNutrition` as optional during `processing`, `extracted`, `needs_confirmation`, and `failed`. The checked-in EF snapshot is historical and must be regenerated with the normal EF migration tooling before applying migrations in a deployment environment. This session intentionally does not run EF commands.

## Debt result

`20260324000000_AddDebtResults` creates the one-to-one `DebtResults` table. Existing historical scans do not receive synthetic DebtResult rows automatically; the application falls back to the current Debt Engine only when a historical row has no persisted result.
