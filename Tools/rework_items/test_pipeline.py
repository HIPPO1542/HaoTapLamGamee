"""End-to-end checks using only generated inputs and temporary files."""

import json
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest

import numpy as np
from PIL import Image, ImageColor, ImageDraw

from rework_icons import OUTLINE, RAMPS, RARITIES, render

HERE = Path(__file__).resolve().parent


def run(program, *args):
    command = [sys.executable, str(HERE / program), *map(str, args)]
    subprocess.run(command, check=True)


class PipelineTests(unittest.TestCase):
    def setUp(self):
        directory = tempfile.TemporaryDirectory()
        self.addCleanup(directory.cleanup)
        self.root = Path(directory.name)
        self.raw = self.root / "raw_items"
        self.raw.mkdir()
        rows = []
        for i, kind in enumerate((0, 1, 5)):
            image = Image.new("RGBA", (40, 36))
            draw = ImageDraw.Draw(image)
            for j, gray in enumerate((0, 85, 170, 255)):
                x = i + 4 + j * 4
                draw.rectangle((x, 8, x + 3, 23), (gray, gray, gray, 128 + j * 40))
            image.putpixel((39, 35), (255, 255, 0, 127))
            image.save(self.raw / f"{i}.png")
            rows.append(dict(id=10 + i, type=kind, iconID=i, part=(0, 300, 600)[i],
                             name=f"Ngọc Rồng Online - Áo {i}", description="Dragon Ball Z | NRO",
                             strRequire=1000))
        self.templates = self.raw / "ItemTemplates.json"
        self.templates.write_text(json.dumps(rows), encoding="utf-8")

    def test_icons(self):
        for element, size, rarity in [("hoa", 32, "rare"), ("loi", 48, "epic"),
                                      ("am_anh", 32, "legendary")]:
            folder = self.root / element
            options = ["--size", size] if size != 32 else []
            run("rework_icons.py", "--input", self.raw, "--output", folder, "--element",
                element, "--rarity", rarity, *options)
            self.assertEqual(len(list(folder.glob("*.png"))), 4)
            with Image.open(folder / "preview_grid.png") as grid:
                self.assertEqual(grid.size, (size * 8, size * 8))
                for i in range(3):
                    with Image.open(folder / f"{i}.png") as icon:
                        self.assertEqual(icon.size, (size, size))
                        self.assertEqual(icon.mode, "RGBA")
                        self.assertEqual(set(np.unique(np.array(icon)[:, :, 3])), {0, 255})
                        expected = {ImageColor.getrgb(c) for c in (*RAMPS[element], OUTLINE, RARITIES[rarity])}
                        self.assertEqual({p[:3] for _, p in icon.getcolors() if p[3]}, expected)
                        self.assertEqual(icon.getpixel((1, 4)), (*ImageColor.getrgb(OUTLINE), 255))
                        self.assertEqual(icon.getpixel((0, 4))[3], 0)
                        self.assertEqual(icon.getpixel((size - 1, 0))[:3], ImageColor.getrgb(RARITIES[rarity]))
                        x, y = (i % 2) * size * 4, (i // 2) * size * 4
                        tile = grid.crop((x, y, x + size * 4, y + size * 4))
                        np.testing.assert_array_equal(np.array(tile), np.array(icon).repeat(4, 0).repeat(4, 1))

    def test_metadata(self):
        data = self.root / "data"
        run("adapt_metadata.py", "--input", self.templates, "--output", data)
        items = json.loads((data / "items.json").read_text(encoding="utf-8"))["items"]
        mapping = json.loads((data / "id_map.json").read_text(encoding="utf-8"))
        self.assertEqual(len(items), 3)
        for i, item in enumerate(items):
            self.assertEqual(set(item), {"id", "code", "name", "slot", "element", "rarity",
                                         "iconPath", "partId", "stats", "description"})
            self.assertEqual(item["id"], 10 + i)
            self.assertEqual(item["name"], f"Áo {i}")
            self.assertEqual(item["description"], "")
            self.assertEqual(item["slot"], ("body", "leg", "costume")[i])
            self.assertEqual(item["iconPath"], f"assets/icons/{i}.png")
            self.assertEqual(item["partId"], (0, 300, 600)[i])
            self.assertEqual(item["stats"], {})
            self.assertEqual(item["element"], "neutral")
            self.assertEqual(item["rarity"], "common")
            self.assertTrue(item["code"])
            self.assertEqual(mapping[str(10 + i)]["strRequire"], 1000)
        mapping["10"].update(id=800, slot="weapon", partId=0)
        edited = self.root / "edited.json"
        edited.write_text(json.dumps(mapping), encoding="utf-8")
        run("adapt_metadata.py", "--input", self.templates, "--output", data / "items.json",
            "--id-map", edited, "--element", "hoa", "--rarity", "rare")
        item = json.loads((data / "items.json").read_text(encoding="utf-8"))["items"][0]
        self.assertEqual((item["id"], item["slot"], item["partId"], item["element"], item["rarity"]),
                         (800, "weapon", 0, "hoa", "rare"))

    def test_optional_tint_and_all_ramps(self):
        with Image.open(self.raw / "0.png") as raw:
            for element in RAMPS:
                result = render(raw, 32, 128, element)
                self.assertEqual(result.getbbox(), (1, 1, 31, 31))
            self.assertEqual(render(raw, 32, 128).getpixel((2, 2)), (0, 0, 0, 255))
        with self.assertRaises(ValueError):
            render(Image.new("RGBA", (4, 4)), 32, 128)


if __name__ == "__main__":
    unittest.main(verbosity=2)
