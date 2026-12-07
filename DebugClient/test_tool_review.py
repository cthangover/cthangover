import unittest

import tool_review


class ToolReviewTests(unittest.TestCase):
    def test_steps_become_escaped_csharp_string_arrays(self):
        self.assertEqual(tool_review.step('wait:12'), 'new[] { "wait", "12" }')
        self.assertEqual(tool_review.step('press:Toolbar/Generate'), 'new[] { "press", "Toolbar/Generate" }')
        self.assertEqual(tool_review.step('set:Kind=palisade'), 'new[] { "set", "Kind", "palisade" }')
        self.assertEqual(tool_review.step('set:Name=a="b"'), 'new[] { "set", "Name", "a=\\"b\\"" }')
        self.assertEqual(tool_review.step('shot:after-generate'), 'new[] { "shot", "after-generate" }')

    def test_bad_steps_are_rejected(self):
        for text in ('wait:0', 'wait:x', 'press:', 'set:Kind', 'set:=1', 'shot:a b', 'click:Ok'):
            with self.assertRaises(ValueError, msg=text):
                tool_review.step(text)

    def test_script_fills_every_placeholder(self):
        source = tool_review.script('fence3d_editor', [tool_review.step('shot:start')], 20, True)
        self.assertNotIn('__', source.replace('__STEPS__', ''))
        self.assertIn('private const string Tool = "fence3d_editor";', source)
        self.assertIn('private const int OpenFrames = 20;', source)
        self.assertIn('private const bool KeepOpen = true;', source)
        self.assertIn('{ new[] { "shot", "start" } }', source)
        with self.assertRaises(ValueError):
            tool_review.script('bad id"', [], 1, False)


if __name__ == '__main__':
    unittest.main()
