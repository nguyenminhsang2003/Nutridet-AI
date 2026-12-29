# Debt Engine Rules

## Quy tắc hiện hành

Rule được bind từ section `DebtEngine`:

- `RuleVersion`.
- `SugarGramsPerCube`.
- `SugarGramsPerWorkoutMinute`.
- `SugarCubeScoreWeight`.
- `CaloriesScoreDivisor`.
- `MaxHealthDamageScore`.
- `MediumScoreThreshold`.
- `HighScoreThreshold`.

Kết quả được lưu trong `DebtResults` theo `OutputNutritionId`. Không tính lại lịch sử theo rule mới nếu đã có DebtResult.

## Ranh giới

- Heuristic sản phẩm, không phải điểm y khoa.
- Model AI không tự tính Debt Engine.
- Agent chỉ đọc rule, không thay đổi rule.
- Mọi thay đổi công thức phải đổi RuleVersion và ghi migration/impact.

## API

```text
GET /api/v1/debt-engine/rule
```
