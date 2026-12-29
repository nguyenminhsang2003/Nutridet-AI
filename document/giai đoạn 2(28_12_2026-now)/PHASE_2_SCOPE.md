# Giai đoạn 2 — NutriDebt AI

## Bối cảnh

Giai đoạn 1 đã kết thúc dang dở. Giai đoạn 2 tiếp tục trên code hiện có, không làm lại từ đầu. Trọng tâm là dọn nền tảng, chuẩn hóa backend/API/frontend và chuẩn bị Agent.

## Mục tiêu

1. Ổn định backend .NET 8 + PostgreSQL/EF.
2. Chốt scan state machine và structured AI result.
3. Đồng bộ migration/snapshot và xử lý dữ liệu cũ.
4. Chuẩn hóa API v1, error response và Angular typed client.
5. Lưu DebtResult/RuleVersion có thể truy nguyên.
6. Hoàn thiện security, ownership, validation và production hardening.
7. Viết test để người phụ trách môi trường chạy xác minh.
8. Chuẩn bị Agent runtime qua `IAgentToolBoundary`.
9. Chỉ đánh giá Flutter sau backend/API/Agent.

## Đã có trong source

- Angular Web client.
- API v1 aliases.
- Structured AI scan và nutrition confirmation/reject.
- Health Invoice, Debt Engine, DebtResult/RuleVersion.
- Daily Ledger/history.
- ApplicationFacade/AgentToolBoundary.
- Error contract và validation filter.

## Chưa hoàn tất

- EF snapshot/migration runtime verification.
- Backfill dữ liệu cũ.
- Gemini timeout/rate-limit/production storage.
- Bộ test được chạy xác minh.
- Agent runtime/guardrails/evals.
- Weekly/monthly ledger.
- Flutter prototype.

## Nguyên tắc

- Không phá dữ liệu lịch sử khi hardening.
- Không đổi Debt Engine mà không đổi RuleVersion.
- Không cho Agent truy cập trực tiếp EF/repository.
- Không để AI tự quyết định business logic.
- Health Damage Score là heuristic sản phẩm, không phải chẩn đoán y khoa.
