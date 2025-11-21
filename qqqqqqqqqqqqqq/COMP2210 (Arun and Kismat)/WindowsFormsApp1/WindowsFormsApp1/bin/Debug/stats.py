# stats.py
import sys
import os

def main():
    if len(sys.argv) < 2:
        print("No master file path provided.")
        return

    path = sys.argv[1]

    if not os.path.exists(path):
        print(f"File not found: {path}")
        return

    with open(path, encoding="utf-8") as f:
        lines = f.readlines()

    # First line is header, so actual records = total lines - 1
    total_records = max(0, len(lines) - 1)

    print(f"Master file: {os.path.basename(path)}")
    print(f"Total records: {total_records}")

    # Optional: show distinct student numbers count
    student_numbers = set()
    for line in lines[1:]:
        parts = line.strip().split("\t")
        if len(parts) >= 2:
            student_numbers.add(parts[1])

    print(f"Distinct students: {len(student_numbers)}")

if __name__ == "__main__":
    main()
