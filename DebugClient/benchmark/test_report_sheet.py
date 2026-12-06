import base64
import hashlib
import io
from pathlib import Path
import tempfile
import unittest

from report_sheet import image_attachments, write_sheet


class ReportSheetTests(unittest.TestCase):
    def test_fragmented_attachment_builds_only_the_requested_jpeg(self):
        from PIL import Image

        with Image.new("RGB", (192, 108), "darkgreen") as image, io.BytesIO() as data:
            image.save(data, format="JPEG")
            payload = data.getvalue()
        checksum = hashlib.sha256(payload).hexdigest()

        def debug(pid, request):
            self.assertEqual(pid, 100)
            self.assertEqual(request["run_id"], "route")
            if request["command"] == "tests.results":
                return {"entries": [{"id": 8, "name": "marsh", "content_type": "image/jpeg",
                                     "size_bytes": len(payload), "sha256": checksum}]}
            self.assertEqual(request["sha256"], checksum)
            offset = request["offset"]
            return {"bytes": base64.b64encode(payload[offset:offset + 77]).decode("ascii")}

        pictures = list(image_attachments(debug, 100, "route"))
        with tempfile.TemporaryDirectory() as name:
            directory = Path(name)
            path = directory / "review.jpg"
            write_sheet(pictures, path)
            self.assertEqual(list(directory.iterdir()), [path])
            with Image.open(path) as sheet:
                self.assertEqual(sheet.size, (1360, 806))


if __name__ == "__main__":
    unittest.main()
