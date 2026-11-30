"""Count valid case reports in the local TSV file (no personal data printed)."""
import argparse
import csv
from pathlib import Path


def summarize(path):
    with Path(path).open(encoding="utf-8-sig", newline="") as stream:
        rows = csv.reader(stream, delimiter="\t", quoting=csv.QUOTE_NONE)
        header = next(rows, None)
        if not header or len(header) != 15 or header[1] != "StudentNumber":
            raise ValueError("Not an Academic Integrity case index")
        valid = [row for row in rows if len(row) == 15 and row[1].strip()]
    return len(valid), len({row[1].strip().casefold() for row in valid})


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("path", type=Path)
    args = parser.parse_args()
    try:
        records, students = summarize(args.path)
    except (OSError, ValueError) as exc:
        parser.exit(1, f"Error: {exc}\n")
    print(f"Total records: {records}\nDistinct students: {students}")


if __name__ == "__main__":
    main()
