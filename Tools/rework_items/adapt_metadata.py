"""Convert authorized item templates to Unity catalog entries and an editable ID map."""

import argparse
import json
from pathlib import Path
import re
import unicodedata

SLOTS = ("head", "body", "leg", "weapon", "costume")
TYPE_MAP = {
    "0": "body", "1": "leg", "2": "weapon", "3": "leg", "4": "weapon",
    "5": "costume", "6": "head", "hat": "head", "hair": "head",
    "shirt": "body", "pants": "leg", "accessory": "weapon", "outfit": "costume",
    **{slot: slot for slot in SLOTS},
}
REFERENCES = re.compile(
    r"\b(?:ng[oọ]c[\s_-]*r[oồ]ng(?:[\s_-]*online)?|nro|dragon[\s_-]*ball"
    r"(?:[\s_-]*(?:online|z|super|gt))?|dbz|goku|vegeta|saiya[nm]?|teamobi)\b"
    r"|(?:https?://|www\.)\S+|<[^>]*>", re.IGNORECASE,
)


def clean(value):
    text = unicodedata.normalize("NFC", str(value or ""))
    return " ".join(REFERENCES.sub(" ", text).split()).strip(" -|:–—")


def integer(value):
    if type(value) is int or isinstance(value, str) and re.fullmatch(r"-?\d+", value):
        n = int(value)
        if -2147483648 <= n <= 2147483647:
            return n
    raise ValueError(f"expected a 32-bit integer, got {value!r}")


def source_icon(item):
    return item.get("icon") if item.get("icon") is not None else item.get("iconID")


def convert(rows, element, rarity, overrides):
    if not isinstance(rows, list) or not isinstance(overrides, dict):
        raise ValueError("expected a template list and an ID map object")
    items, mapping, seen = [], {}, set()
    for row in rows:
        if not isinstance(row, dict):
            raise ValueError("each template must be an object")
        source_id = str(integer(row["id"]))
        override = overrides.get(source_id, {})
        item_id = integer(override.get("id", source_id))
        if source_id in mapping or item_id in seen:
            raise ValueError(f"duplicate source or output id for {source_id}")
        seen.add(item_id)
        kind = str(row["type"]).strip().lower()
        slot = override.get("slot", TYPE_MAP.get(kind, "costume"))
        if slot not in SLOTS:
            raise ValueError(f"invalid slot for {source_id}")
        part = row.get("part")
        part_id = integer(override.get("partId", -1 if part is None else part))
        icon_id = integer(override.get("iconID", source_icon(row)))
        name = clean(row.get("name")) or f"Item {item_id}"
        items.append(dict(
            id=item_id, code=f"item_{item_id}", name=name, slot=slot, element=element,
            rarity=rarity, iconPath=f"assets/icons/{icon_id}.png" if icon_id >= 0 else "",
            partId=part_id, stats={}, description=clean(row.get("description")),
        ))
        mapping[source_id] = dict(
            id=item_id, sourceType=row["type"], slot=slot, iconID=icon_id, partId=part_id,
            strRequire=row.get("strRequire", 0), reviewType=kind not in TYPE_MAP and "slot" not in override,
        )
    return {"items": items}, mapping


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--input", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True, help="data folder or items.json path")
    parser.add_argument("--id-map", type=Path, help="reuse edited id_map.json")
    parser.add_argument("--element", default="neutral")
    parser.add_argument("--rarity", default="common", choices=("common", "rare", "epic", "legendary"))
    args = parser.parse_args()
    output = args.output if args.output.suffix.lower() == ".json" else args.output / "items.json"
    map_file = output.with_name("id_map.json")
    if len({args.input.resolve(), output.resolve(), map_file.resolve()}) != 3:
        parser.error("input, catalog and output map must have separate paths")
    try:
        rows = json.loads(args.input.read_text(encoding="utf-8-sig"))
        if isinstance(rows, dict):
            rows = rows.get("items", rows.get("ItemTemplates", rows.get("templates")))
        overrides = json.loads(args.id_map.read_text(encoding="utf-8-sig")) if args.id_map else {}
        catalog, mapping = convert(rows, args.element, args.rarity, overrides)
        output.parent.mkdir(parents=True, exist_ok=True)
        for path, content in [(output, catalog), (map_file, mapping)]:
            path.write_text(json.dumps(content, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    except (OSError, ValueError, KeyError, TypeError, AttributeError) as error:
        parser.error(str(error))
    print(f"Converted {len(mapping)} items + id_map.json")


if __name__ == "__main__":
    main()
