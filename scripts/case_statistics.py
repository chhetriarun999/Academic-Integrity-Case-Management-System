"""Summarize fictional v2 case XML records without printing names or IDs."""
import argparse
from pathlib import Path
import xml.etree.ElementTree as ET


def summarize(folder):
    count, students = 0, set()
    for path in Path(folder).glob('*.xml'):
        record = ET.parse(path).getroot()
        number = (record.findtext('StudentNumber') or '').strip()
        if record.tag != 'CaseRecord' or not number:
            raise ValueError(f'Invalid case file: {path.name}')
        count += 1
        students.add(number.casefold())
    return count, len(students)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('folder', type=Path)
    args = parser.parse_args()
    if not args.folder.is_dir():
        parser.error('Case directory does not exist')
    try:
        cases, students = summarize(args.folder)
    except (ValueError, OSError, ET.ParseError) as exc:
        parser.exit(1, f'Error: {exc}\n')
    print(f'Total cases: {cases}\nDistinct students: {students}')
