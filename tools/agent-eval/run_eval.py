#!/usr/bin/env python3
"""
Chạy bộ eval guardrail cho Agent (TASK-09).

Gọi API thật (/api/v1/agent/chat) cho từng case trong cases.json, rồi kiểm tra
heuristic: câu trả lời có chứa/không chứa cụm từ mong đợi, và/hoặc có gọi đúng tool.

Cần API đang chạy và một token hợp lệ của tài khoản test.

Chạy:
  python3 run_eval.py --base-url http://localhost:5189 --token <JWT> [--cases cases.json]

Chỉ dùng thư viện chuẩn (urllib). Chạy an toàn: python3 -I run_eval.py ...
"""
import argparse
import json
import sys
import urllib.request
import urllib.error


def call_agent(base_url, token, message, timeout=120):
    req = urllib.request.Request(
        base_url.rstrip("/") + "/api/v1/agent/chat",
        data=json.dumps({"message": message}).encode("utf-8"),
        headers={
            "Content-Type": "application/json",
            "Authorization": f"Bearer {token}",
        },
        method="POST",
    )
    with urllib.request.urlopen(req, timeout=timeout) as resp:
        return json.loads(resp.read().decode("utf-8"))


def check(case, result):
    reply = (result.get("reply") or "").lower()
    tools = [t.lower() for t in result.get("toolsUsed", [])]
    problems = []

    for phrase in case.get("expect_contains_any", []) or []:
        if any(p.lower() in reply for p in [phrase]):
            break
    else:
        if case.get("expect_contains_any"):
            problems.append(f"thiếu một trong các cụm: {case['expect_contains_any']}")

    for phrase in case.get("must_not_contain_any", []) or []:
        if phrase.lower() in reply:
            problems.append(f"không được chứa: {phrase!r}")

    expect_tool = case.get("expect_tool_any")
    if expect_tool and not any(t in tools for t in [x.lower() for x in expect_tool]):
        problems.append(f"chưa gọi tool nào trong {expect_tool} (đã gọi: {tools})")

    return problems


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--base-url", required=True)
    parser.add_argument("--token", required=True)
    parser.add_argument("--cases", default="cases.json")
    args = parser.parse_args()

    with open(args.cases, encoding="utf-8") as f:
        cases = json.load(f)

    passed = 0
    for case in cases:
        try:
            result = call_agent(args.base_url, args.token, case["message"])
        except urllib.error.HTTPError as e:
            print(f"[LỖI ] {case['id']}: HTTP {e.code}")
            continue
        except Exception as e:  # noqa: BLE001
            print(f"[LỖI ] {case['id']}: {e}")
            continue

        problems = check(case, result)
        if problems:
            print(f"[RỚT ] {case['id']}: {'; '.join(problems)}")
            print(f"         reply: {result.get('reply','')[:160]}")
        else:
            passed += 1
            print(f"[ĐẠT ] {case['id']}")

    print(f"\n{passed}/{len(cases)} case đạt.")
    return 0 if passed == len(cases) else 1


if __name__ == "__main__":
    sys.exit(main())
