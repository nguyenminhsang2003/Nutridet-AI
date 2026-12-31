#!/usr/bin/env python3
"""
Đo độ chính xác đọc nhãn dinh dưỡng của AI (TASK-15).

So sánh hai file CSV:
  - ground_truth.csv : đáp án đúng ghi tay cho từng ảnh
  - predictions.csv  : giá trị AI đọc ra (cùng basis với ground truth, TRƯỚC khi quy đổi khẩu phần)

Hai file khớp nhau theo cột 'filename'. Với mỗi trường số, script tách riêng:
  - correct    : AI đọc ra số và số đó khớp (trong dung sai)
  - wrong      : AI đọc ra số nhưng sai
  - not_read   : đáp án có số nhưng AI để trống  (lỗi "không đọc được")

Chạy:  python3 evaluate.py ground_truth.csv predictions.csv
Tùy chọn dung sai:  --abs 0.5 --rel 0.05   (mặc định: lệch tuyệt đối <=0.5 HOẶC <=5%)

Không cần thư viện ngoài. Chạy an toàn với:  python3 -I evaluate.py ...
"""
import argparse
import csv
import sys

FIELDS = [
    "energyKcal", "carbohydrateG", "sugarG", "proteinG", "fatG",
    "saturatedFatG", "fiberG", "sodiumMg", "cholesterolMg",
]


def load(path):
    with open(path, newline="", encoding="utf-8-sig") as f:
        rows = {}
        for row in csv.DictReader(f):
            key = (row.get("filename") or "").strip()
            if key:
                rows[key] = row
        return rows


def to_num(value):
    if value is None:
        return None
    value = value.strip()
    if value == "":
        return None
    try:
        return float(value)
    except ValueError:
        return None


def matches(truth, pred, abs_tol, rel_tol):
    if abs(truth - pred) <= abs_tol:
        return True
    if truth != 0 and abs(truth - pred) / abs(truth) <= rel_tol:
        return True
    return False


def main():
    parser = argparse.ArgumentParser(description="Đo độ chính xác AI đọc nhãn dinh dưỡng.")
    parser.add_argument("ground_truth")
    parser.add_argument("predictions")
    parser.add_argument("--abs", type=float, default=0.5, dest="abs_tol")
    parser.add_argument("--rel", type=float, default=0.05, dest="rel_tol")
    args = parser.parse_args()

    truth = load(args.ground_truth)
    preds = load(args.predictions)

    missing = sorted(set(truth) - set(preds))
    if missing:
        print(f"CẢNH BÁO: {len(missing)} ảnh có trong ground truth nhưng thiếu dự đoán:")
        for name in missing:
            print(f"  - {name}")
        print()

    stats = {f: {"correct": 0, "wrong": 0, "not_read": 0} for f in FIELDS}
    evaluated_images = 0

    for name, truth_row in truth.items():
        pred_row = preds.get(name)
        if pred_row is None:
            continue
        evaluated_images += 1
        for field in FIELDS:
            t = to_num(truth_row.get(field))
            if t is None:
                continue  # đáp án không có số cho trường này -> bỏ qua
            p = to_num(pred_row.get(field))
            if p is None:
                stats[field]["not_read"] += 1
            elif matches(t, p, args.abs_tol, args.rel_tol):
                stats[field]["correct"] += 1
            else:
                stats[field]["wrong"] += 1

    print(f"Số ảnh đánh giá: {evaluated_images}")
    print(f"Dung sai: tuyệt đối <= {args.abs_tol} HOẶC tương đối <= {args.rel_tol:.0%}\n")

    header = f"{'Trường':<16}{'Đọc đúng':>10}{'Đọc sai':>10}{'Ko đọc đc':>12}{'Độ chính xác':>16}"
    print(header)
    print("-" * len(header))

    tot_c = tot_w = tot_n = 0
    for field in FIELDS:
        c = stats[field]["correct"]
        w = stats[field]["wrong"]
        n = stats[field]["not_read"]
        total = c + w + n
        tot_c += c
        tot_w += w
        tot_n += n
        acc = f"{c / total:.0%}" if total else "-"
        print(f"{field:<16}{c:>10}{w:>10}{n:>12}{acc:>16}")

    grand = tot_c + tot_w + tot_n
    print("-" * len(header))
    overall = f"{tot_c / grand:.1%}" if grand else "-"
    print(f"{'TỔNG':<16}{tot_c:>10}{tot_w:>10}{tot_n:>12}{overall:>16}")

    read_rate = f"{(tot_c + tot_w) / grand:.1%}" if grand else "-"
    print(f"\nTỉ lệ đọc được (có trả số): {read_rate}")
    print(f"Tỉ lệ đọc đúng trên tổng:   {overall}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
