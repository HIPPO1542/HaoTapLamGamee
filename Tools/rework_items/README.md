# Item icon and catalog tools

Use Python 3.10+ and original or authorized PNG files. Run these commands from the Unity project root. On Windows the existing Tools folder also resolves as tools.

## Build a review set

Place the PNGs directly in raw_items with numeric names matching iconID, for example 42.png. Put ItemTemplates.json in the same folder. Run in PowerShell.

```powershell
py -m venv .venv-items
.\.venv-items\Scripts\python.exe -m pip install -r Tools/rework_items/requirements.txt
.\.venv-items\Scripts\python.exe Tools/rework_items/test_pipeline.py
.\.venv-items\Scripts\python.exe Tools/rework_items/rework_icons.py --input raw_items --output item_review/assets/icons --size 32 --element hoa --rarity rare
.\.venv-items\Scripts\python.exe Tools/rework_items/adapt_metadata.py --input raw_items/ItemTemplates.json --output item_review/data --element hoa --rarity rare
```

On Linux or macOS use python3 -m venv .venv-items and .venv-items/bin/python in place of the Windows executable.

## Icon options

- Omit --element to preserve source colors. Options are kim, moc, thuy, hoa, tho, loi, phong, am_anh and trieu_hoan. The converter assigns a single element per run. Split mixed sets into groups or omit the flag. Palettes have no effect on gameplay.
- --size accepts 32 (default) or 48. --alpha-threshold accepts 1–255 and defaults to 128. Pixels below the threshold disappear. Remaining pixels become opaque.
- The tool trims, fits to a square with a two-pixel margin, scales with nearest-neighbor sampling and draws a one-pixel outer outline. Each element maps luminance to four discrete colors. --rarity adds a one-pixel-wide upper-right corner in common, rare, epic or legendary. Omit it to skip the mark.
- The output folder receives the original basenames with .png and a sorted 4x preview_grid.png. Use separate folders per batch. Files with matching output names are overwritten. Fully transparent, unreadable or vanishing inputs cause a nonzero exit with the offending filename. Earlier outputs may already exist.

## Metadata and review

The converter reads a JSON array or an object wrapping the array under items, templates or ItemTemplates. It writes the Unity wrapper {"items": [...]} plus id_map.json. Default element is neutral and rarity is common. Numeric type mappings are configurable assumptions.

| Source type | Target slot |
| --- | --- |
| 0, shirt, body | body |
| 1, 3, pants, leg | leg |
| 2, 4, accessory, weapon | weapon |
| 5, outfit, costume | costume |
| 6, hat, hair, head | head |
| Other | costume with reviewType set in the map |

The converter removes known third-party names, tags and URLs. Review remaining names, descriptions and permissions before publishing. It keeps strRequire in the map and leaves stats empty. Review every part ID against data/parts.json. Zero is valid. Use -1 for no visual. A costume ID must match an entry in costumes. Icon files are named by iconID and referenced as assets/icons/<iconID>.png. A negative iconID gives an empty path.

Edit id, slot, iconID or partId under the original ID in id_map.json. Reapply the edits to a fresh folder.

```powershell
.\.venv-items\Scripts\python.exe Tools/rework_items/adapt_metadata.py --input raw_items/ItemTemplates.json --output item_review/revised --id-map item_review/data/id_map.json --element hoa --rarity rare
```

Merge reviewed rows into Assets/_Project/Data/Resources/data/items.json preserving existing IDs, including gear and demo items. Copy individual icons into Assets/_Project/Data/Resources/assets/icons and keep the grid outside Unity. Import as Sprite (Single) with Point, 32 PPU, no compression or mipmaps. Keep the generated Unity .meta files. The CLI leaves the live catalog untouched when using these commands.
