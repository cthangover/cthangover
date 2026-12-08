import unittest

import rain_review


class ProbeGridTests(unittest.TestCase):
    def test_grid_includes_the_far_edge_on_the_step(self):
        self.assertEqual(rain_review.grid_spec('30,70,150,190,1'), (30.0, 70.0, 150.0, 190.0, 1.0, 121, 121))
        self.assertEqual(rain_review.grid_spec('0,0,10,5,4')[5:], (3, 2))
        with self.assertRaises(ValueError):
            rain_review.grid_spec('10,0,0,10,1')
        with self.assertRaises(ValueError):
            rain_review.grid_spec('0,0,10,10,0')

    def test_bands_cover_every_row_within_the_sample_budget(self):
        rows, cols = 121, 121
        plan = rain_review.bands(rows, cols)
        self.assertEqual(sum(count for _, count in plan), rows)
        self.assertEqual([first for first, _ in plan], list(range(0, rows, plan[0][1])))
        self.assertTrue(all(count * cols <= rain_review.SURVEY_GRID_SAMPLES for _, count in plan))
        self.assertEqual(rain_review.bands(1, 10000), [(0, 1)])

    def test_tiles_cover_the_rectangle(self):
        parts = rain_review.tiles(30, 70, 150, 190)
        self.assertEqual(len(parts), 16)
        self.assertEqual(parts[0], (30.0, 70.0, 60.0, 100.0))
        self.assertEqual(parts[-1], (120.0, 160.0, 150.0, 190.0))
        self.assertEqual(rain_review.tiles(0, 0, 40, 10), [(0.0, 0.0, 30.0, 10.0), (30.0, 0.0, 40, 10)])

    def test_edge_placements_are_reported_once(self):
        tree = {'profile': 'birch', 'x': 60.0, 'z': 80.0}
        self.assertEqual(rain_review.unique([tree, dict(tree), {'profile': 'oak', 'x': 60.0, 'z': 80.0}]),
                         [tree, {'profile': 'oak', 'x': 60.0, 'z': 80.0}])

    def test_scripts_get_csharp_literals(self):
        source = rain_review.fill(rain_review.SURVEY_GRID, X0=30.0, Z0=70.0, STEP=1.0, COLS=121, ROW0=33, ROWS=33)
        self.assertIn('X0 = 30.0f, Z0 = 70.0f, Step = 1.0f', source)
        self.assertIn('Cols = 121, Row0 = 33, Rows = 33', source)
        self.assertNotIn('__', source)


if __name__ == '__main__':
    unittest.main()
