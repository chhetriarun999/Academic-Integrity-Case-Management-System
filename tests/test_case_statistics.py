import tempfile
import unittest
from pathlib import Path
from scripts.case_statistics import summarize

HEADER = ["StudentName", "StudentNumber"] + [f"Field{i}" for i in range(13)]

class StatisticsTests(unittest.TestCase):
    def check(self, rows, expected):
        with tempfile.TemporaryDirectory() as temp:
            path = Path(temp) / "cases.tsv"
            path.write_text("\n".join("\t".join(row) for row in [HEADER] + rows), encoding="utf-8-sig")
            self.assertEqual(summarize(path), expected)

    def test_empty(self):
        self.check([], (0, 0))

    def test_valid_and_duplicate_students(self):
        self.check([["Demo", "D1"] + [""] * 13, ["Demo", "d1"] + [""] * 13, ["Demo", "D2"] + [""] * 13], (3, 2))

    def test_malformed_and_blank_numbers(self):
        self.check([["broken"], ["Demo", ""] + [""] * 13, ["Demo", "D1"] + [""] * 13], (1, 1))

    def test_wrong_header(self):
        with tempfile.TemporaryDirectory() as temp:
            path = Path(temp) / "wrong.txt"
            path.write_text("not a case index")
            with self.assertRaises(ValueError):
                summarize(path)

if __name__ == "__main__":
    unittest.main()
