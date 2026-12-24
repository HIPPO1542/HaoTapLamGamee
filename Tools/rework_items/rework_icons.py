"""Build crisp, transparent item icons and a 4x inspection sheet."""

import argparse
import math
from pathlib import Path

import numpy as np
from PIL import Image, ImageColor, ImageFilter

RAMPS = {
    "kim": ("#3A2C1A", "#8C6D2E", "#D9B44A", "#FFF1A8"),
    "moc": ("#152E1E", "#2D6A3E", "#58B368", "#B8F2B0"),
    "thuy": ("#112442", "#1E5AA8", "#4DA6FF", "#C2F0FF"),
    "hoa": ("#3D1114", "#A82424", "#F25C2A", "#FFD470"),
    "tho": ("#2E1E14", "#6E472B", "#B57B45", "#E8C38E"),
    "loi": ("#22143B", "#5B2EA6", "#9D6BFF", "#F7F08A"),
    "phong": ("#12302E", "#247A70", "#5CE0C8", "#D9FFF6"),
    "am_anh": ("#120C1C", "#361D54", "#6E3AA8", "#C49BFF"),
    "trieu_hoan": ("#2B1433", "#8A2B6E", "#E063B8", "#FFE0F7"),
}
RARITIES = {
    "common": "#8B9BB4", "rare": "#3B82F6", "epic": "#A855F7", "legendary": "#F59E0B",
}
OUTLINE = "#1A1423"
NEAREST = Image.Resampling.NEAREST


def render(source, size, threshold, element=None, rarity=None):
    pixels = np.array(source.convert("RGBA"))
    visible = pixels[:, :, 3] >= threshold
    if not visible.any():
        raise ValueError("no visible pixels above the alpha threshold")
    pixels[~visible] = 0
    pixels[visible, 3] = 255
    if element:
        rgb = pixels[visible, :3]
        luminance = rgb @ np.array([0.2126, 0.7152, 0.0722])
        ramp = np.array([ImageColor.getrgb(c) for c in RAMPS[element]], dtype=np.uint8)
        pixels[visible, :3] = ramp[np.rint(luminance * (3 / 255)).astype(int)]

    image = Image.fromarray(pixels)
    image = image.crop(image.getchannel("A").getbbox())
    scale = (size - 4) / max(image.size)
    image = image.resize(tuple(max(1, round(n * scale)) for n in image.size), NEAREST)
    mask = image.getchannel("A")
    if not mask.getbbox():
        raise ValueError("no visible pixels after downscaling")
    result = Image.new("RGBA", (size, size))
    origin = ((size - image.width) // 2, (size - image.height) // 2)
    silhouette = Image.new("L", result.size)
    silhouette.paste(mask, origin)
    result.paste(OUTLINE, (0, 0, size, size), silhouette.filter(ImageFilter.MaxFilter(3)))
    result.paste(image, origin, mask)
    if rarity:
        tint = ImageColor.getrgb(RARITIES[rarity]) + (255,)
        for x, y in [(0, 0), (0, 1), (1, 0)]:
            result.putpixel((size - 1 - x, y), tint)
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--input", required=True, type=Path)
    parser.add_argument("--output", required=True, type=Path)
    parser.add_argument("--size", type=int, choices=(32, 48), default=32)
    parser.add_argument("--alpha-threshold", type=int, default=128)
    parser.add_argument("--element", choices=RAMPS)
    parser.add_argument("--rarity", choices=RARITIES)
    args = parser.parse_args()
    if not 1 <= args.alpha_threshold <= 255:
        parser.error("--alpha-threshold must be between 1 and 255")
    if not args.input.is_dir() or args.input.resolve() == args.output.resolve():
        parser.error("select an existing input folder and a separate output folder")
    files = sorted(p for p in args.input.iterdir() if p.is_file()
                   and p.suffix.lower() == ".png" and p.name.lower() != "preview_grid.png")
    if not files:
        parser.error("no PNG files found")
    if len({p.stem.casefold() for p in files}) != len(files):
        parser.error("duplicate output file names")
    args.output.mkdir(parents=True, exist_ok=True)
    columns = math.ceil(math.sqrt(len(files)))
    size = args.size
    grid = Image.new("RGBA", (columns * size, math.ceil(len(files) / columns) * size))
    for i, path in enumerate(files):
        try:
            with Image.open(path) as source:
                icon = render(source, size, args.alpha_threshold, args.element, args.rarity)
        except (OSError, ValueError) as error:
            parser.error(f"{path}: {error}")
        icon.save(args.output / (path.stem + ".png"))
        grid.paste(icon, (i % columns * size, i // columns * size))
    grid.resize((grid.width * 4, grid.height * 4), NEAREST).save(args.output / "preview_grid.png")
    print(f"Processed {len(files)} icons at {size}x{size} + preview_grid.png")


if __name__ == "__main__":
    main()
