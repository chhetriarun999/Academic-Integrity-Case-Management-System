import tempfile
import unittest
from pathlib import Path
from scripts.case_statistics import summarize


class CaseStatisticsTests(unittest.TestCase):
    def test_empty(self):
        with tempfile.TemporaryDirectory() as folder:
            self.assertEqual(summarize(folder), (0, 0))

    def test_distinct(self):
        with tempfile.TemporaryDirectory() as folder:
            for i, number in enumerate(['DEMO-001', 'demo-001', 'DEMO-002']):
                (Path(folder) / f'{i}.xml').write_text(f'<CaseRecord><StudentNumber>{number}</StudentNumber></CaseRecord>')
            self.assertEqual(summarize(folder), (3, 2))

    def test_invalid(self):
        with tempfile.TemporaryDirectory() as folder:
            (Path(folder) / 'x.xml').write_text('<CaseRecord/>')
            with self.assertRaises(ValueError):
                summarize(folder)
