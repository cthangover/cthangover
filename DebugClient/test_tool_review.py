import unittest

import tool_review


class ToolReviewTests(unittest.TestCase):
    def test_steps_become_escaped_csharp_string_arrays(self):
        self.assertEqual(tool_review.step('wait:12'), 'new[] { "wait", "12" }')
        self.assertEqual(tool_review.step('sleep:2500'), 'new[] { "sleep", "2500" }')
        self.assertEqual(tool_review.step('press:Toolbar/Generate'), 'new[] { "press", "Toolbar/Generate" }')
        self.assertEqual(tool_review.step('set:Kind=palisade'), 'new[] { "set", "Kind", "palisade" }')
        self.assertEqual(tool_review.step('set:Name=a="b"'), 'new[] { "set", "Name", "a=\\"b\\"" }')
        self.assertEqual(tool_review.step('shot:after-generate'), 'new[] { "shot", "after-generate" }')

    def test_input_steps_carry_node_fractions_and_flags(self):
        self.assertEqual(tool_review.step('click:LocationSurface@0.5,0.25'),
                         'new[] { "click", "LocationSurface", "0.5", "0.25", "" }')
        self.assertEqual(tool_review.step('click:View/Surface@1,0,right,shift'),
                         'new[] { "click", "View/Surface", "1", "0", "right,shift" }')
        self.assertEqual(tool_review.step('drag:LocationSurface@0.2,0.3>0.6,0.7'),
                         'new[] { "drag", "LocationSurface", "0.2", "0.3", "0.6", "0.7" }')
        self.assertEqual(tool_review.step('key:Delete'), 'new[] { "key", "Delete" }')
        self.assertEqual(tool_review.step('key:Ctrl+S'), 'new[] { "key", "Ctrl+S" }')

    def test_entity_step_carries_key_and_optional_mod(self):
        self.assertEqual(tool_review.step('entity:ognishchanin/hero_dressed'),
                         'new[] { "entity", "ognishchanin/hero_dressed", "" }')
        self.assertEqual(tool_review.step('entity:ognishchanin/hero_dressed@ognishchanin_game'),
                         'new[] { "entity", "ognishchanin/hero_dressed", "ognishchanin_game" }')

    def test_window_size_is_parsed_and_filled(self):
        self.assertEqual(tool_review.window_size('1280x800'), (1280, 800))
        for text in ('1280', '80x60', 'axb', '1280x800x2'):
            with self.assertRaises(ValueError, msg=text):
                tool_review.window_size(text)
        source = tool_review.script('fence3d_editor', [], 20, False, (1280, 800))
        self.assertIn('private const int Width = 1280;', source)
        self.assertIn('private const int Height = 800;', source)
        self.assertIn('private const int Width = 0;', tool_review.script('fence3d_editor', [], 20, False))

    def test_bad_steps_are_rejected(self):
        for text in ('wait:0', 'wait:x', 'press:', 'set:Kind', 'set:=1', 'shot:a b', 'click:Ok',
                     'click:Ok@x,1', 'click:Ok@1,1,middle', 'drag:Ok@1,1', 'key:', 'key:a b',
                     'sleep:0', 'sleep:20001', 'sleep:x', 'entity:', 'entity:a b', 'entity:a@', 'entity:a@b-c'):
            with self.assertRaises(ValueError, msg=text):
                tool_review.step(text)

    def test_script_fills_every_placeholder(self):
        source = tool_review.script('fence3d_editor', [tool_review.step('shot:start')], 20, True)
        self.assertNotIn('__', source.replace('__STEPS__', ''))
        self.assertIn('private const string Tool = "fence3d_editor";', source)
        self.assertIn('private const int OpenFrames = 20;', source)
        self.assertIn('private const bool KeepOpen = true;', source)
        self.assertIn('private const bool Reuse = false;', source)
        self.assertIn('private const bool Reuse = true;', tool_review.script('fence3d_editor', [], 20, True, reuse=True))
        self.assertIn('{ new[] { "shot", "start" } }', source)
        with self.assertRaises(ValueError):
            tool_review.script('bad id"', [], 1, False)


if __name__ == '__main__':
    unittest.main()
