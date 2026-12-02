import json
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest

SCRIPT = Path(__file__).with_name('summarize_npc_audit.py')


class AuditSummaryTests(unittest.TestCase):
    def run_summary(self, batches, *args):
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp)
            manifest = root / 'manifest.json'
            manifest.write_text(json.dumps({'npcs': [{'index': n} for n in range(1, 6)]}), encoding='utf-8')
            files = []
            for i, rows in enumerate(batches):
                file = root / f'batch{i}.jsonl'
                file.write_text(''.join(json.dumps(row) + '\n' for row in rows), encoding='utf-8')
                files.append(file)
            return subprocess.check_output([sys.executable, SCRIPT, *args, '--manifest', manifest, *files], text=True)

    @staticmethod
    def row(index, clicked=False, pages=0, errors=()):
        return {'index': index, 'name': f'NPC {index}', 'clicked': clicked,
                'pages': [{'page': i} for i in range(pages)], 'errors': list(errors)}

    def test_only_real_dialogue_counts_as_covered(self):
        output = self.run_summary([[self.row(1), self.row(2, True, 3), self.row(3, True, 1, ('link_failed',)), self.row(4, True)]])
        self.assertIn('ok=1 with_errors=1 incomplete=2', output)
        self.assertIn('manifest=5 pending=4', output)

    def test_resume_does_not_replace_good_result_with_empty_retry(self):
        output = self.run_summary([[self.row(2, True, 3), self.row(3, errors=('timeout',))],
                                   [self.row(2), self.row(3, True, 1), self.row(9, True, 1)]], '--pending')
        self.assertEqual(output.strip(), '1,4,5')


if __name__ == '__main__':
    unittest.main()
