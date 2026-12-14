from pathlib import Path
import re
import sqlite3
import unittest

root = Path(__file__).resolve().parents[1]
source = (root / 'KitRelay/Data/Sql.cs').read_text(encoding='utf-8')
patterns = dict(re.findall(r'public const string (\w+)\s*=\s*(.*?);', source))

def sql(key):
    result = []
    for piece in re.findall(r'"[^"\n]*"|[A-Za-z_][A-Za-z_0-9]*', patterns[key]):
        result.append(piece[1:-1] if piece.startswith('"') else sql(piece))
    return ''.join(result)

class SqlCheck(unittest.TestCase):
    def setUp(self):
        self.db = sqlite3.connect(':memory:')
        for key in ('LoanTable', 'CatalogTable', 'HistoryTable', 'MetaTable', 'LoanIndex'):
            self.db.execute(sql(key))
        self.db.execute(sql('StockAdd'), ('DEMO', 'Demo camera', 'AV', 'Lab', 5, 1, 1, ''))
        self.row = ('open-id', 'Demo camera', 'Demo borrower', '2026-12-14', 0, 'demo', 'AV', 'Lab', '', 3, 0, 0, '')
        self.db.execute(sql('Add'), self.row)
        self.db.commit()

    def tearDown(self):
        self.db.close()

    def test_casefold_and_archived_hold(self):
        self.db.execute('UPDATE loans SET archived=1')
        self.assertEqual(self.db.execute(sql('Capacity'), ('demo',)).fetchone(), (4,))
        self.assertEqual(self.db.execute(sql('Out'), ('DEMO',)).fetchone(), (3,))
        self.assertEqual(self.db.execute(sql('Other'), ('DEMO', 'open-id')).fetchone(), (0,))

    def test_partial_return_statements(self):
        rest = list(self.row); rest[9] -= 1
        receipt = list(self.row); receipt[0] = 'receipt-id'; receipt[4] = 1; receipt[9] = 1
        with self.db:
            self.db.execute(sql('Update'), (*rest[1:], rest[0]))
            self.db.execute(sql('Add'), receipt)
        self.assertEqual(self.db.execute(sql('Out'), ('DEMO',)).fetchone(), (2,))
        self.assertCountEqual(self.db.execute(sql('Read')).fetchall(), [tuple(rest), tuple(receipt)])

    def test_bad_import_rolls_back(self):
        with self.assertRaises(sqlite3.IntegrityError):
            with self.db:
                self.db.execute(sql('StockAdd'), ('EXTRA', 'New Item', '', '', 1, 0, 0, ''))
                self.db.execute(sql('Add'), self.row)
        self.assertEqual(len(self.db.execute(sql('Catalog')).fetchall()), 1)

    def test_service_bounds(self):
        with self.assertRaises(sqlite3.IntegrityError):
            self.db.execute(sql('StockUpdate'), ('Invalid', '', '', 2, 3, 0, '', 'DEMO'))

if __name__ == '__main__':
    unittest.main(verbosity=2)
