"""Build the reviewed eight-element pack. Run from any folder with Python 3.10+."""

from collections import Counter
import json
from pathlib import Path
import re
import unicodedata

import numpy as np
from PIL import Image, ImageColor, ImageDraw, ImageFilter, ImageFont

from adapt_metadata import source_icon
from rework_icons import OUTLINE, RAMPS, RARITIES, render

ROOT = Path(__file__).resolve().parents[2]
RAW = ROOT / "raw_items"
OUT = ROOT / "item_review/curated"
CATALOG = ROOT / "Assets/_Project/Scripts/Client/Characters/Modular"
ELEMENTS = ("kim", "moc", "thuy", "hoa", "tho", "loi", "am_anh", "trieu_hoan")
LABELS = ("Kim", "Mộc", "Thủy", "Hỏa", "Thổ", "Lôi", "Ám Ảnh", "Triệu Hoán")
ROLES = ("giap", "quan", "vu_khi", "hai", "bao_vat", "linh_y")
COLUMNS = ("Giáp phục", "Hộ chân", "Vũ khí", "Hài", "Pháp bảo", "Linh trang")
SLOTS = ("body", "leg", "weapon", "leg", "weapon", "costume")
TIERS = ("rare", "common", "epic", "rare", "epic", "legendary")

# Source template IDs are deliberate art-direction choices, never Unity part IDs.
# Within a row the order matches ROLES. Recheck image quality at every build.
PACK = {
    "kim": [
        (5, "Thiết Giáp Ngân Giác", "Hai chóp thép ôm lấy vai, hất lệch mũi giáo đâm ngang."),
        (172, "Hộ Cước Bạch Ngân", "Từng vảy bạc lồng vào nhau theo nhịp co duỗi của đầu gối."),
        (265, "Kim Quyền Phá Ấn", "Dấu triện trên mu bàn tay in vết cháy vàng lên cửa đá."),
        (277, "Hài Nhật Luân", "Hai đĩa đồng bên cổ chân ngân khẽ khi người mang đổi thế."),
        (992, "Nhẫn Song Ngân", "Hai sợi bạc quấn quanh vành nhẫn, giữ lại tiếng búa cuối cùng của người thợ."),
        (1716, "Chiến Y Hoàng Kim", "Thợ rèn thành cổ đã dát cả một mùa nắng lên từng lá giáp."),
    ],
    "moc": [
        (1050, "Áo Chồi Non", "Người giữ rừng khâu hai vạt áo bằng rễ mềm của cây cổ thụ."),
        (1053, "Quần Lá Sâu", "Vạt lá phủ ngoài ống quần hứng lấy những giọt sương đầu ngày."),
        (1304, "Kiếm Tâm Mộc", "Thanh kiếm tạc từ lõi cây vẫn trổ một chồi nhỏ sau mỗi mùa mưa."),
        (28, "Hài Vỏ Bần", "Đế bần nhẹ đến mức người hái thuốc có thể bước trên thảm rêu non."),
        (1259, "Bình Sương Lục", "Một nhánh dây leo quấn quanh cổ bình, chắt sương thành linh dịch."),
        (1110, "Cánh Diệp Linh", "Mỗi chiếc lông là một lá bồ đề được thần rừng trao lại."),
    ],
    "thuy": [
        (1048, "Pháp Bào Lam Triều", "Nước triều lên đến đâu, đường thêu trên cổ áo ánh xanh đến đó."),
        (651, "Quần Lưu Thủy", "Dải ngọc ở thắt lưng giữ cho lớp lụa luôn mát như nước suối."),
        (562, "Găng Bạch Sương", "Hơi lạnh đọng thành những hạt băng nhỏ trên đầu ngón tay."),
        (29, "Hài Băng Lam", "Mỗi bước qua vũng nước để lại một bông tuyết mỏng."),
        (561, "Nhẫn Sóng Đôi", "Hai làn nước chạy ngược chiều trong lòng chiếc nhẫn trong suốt."),
        (1531, "Cánh Thủy Nguyệt", "Dưới trăng, từng lớp lông hóa thành sóng bạc trên mặt hồ."),
    ],
    "hoa": [
        (238, "Giáp Lò Hồng", "Than hồng ẩn dưới giáp vai bừng sáng khi người mặc vào thế thủ."),
        (250, "Quần Tàn Dương", "Tua lụa bên hông cuộn lên như ngọn lửa trong gió chiều."),
        (262, "Hộ Uyển Xích Viêm", "Ba đốt giáp dồn hơi nóng về nắm tay trước lúc tung đòn."),
        (274, "Hài Than Đỏ", "Đế giày ép từ tro núi lửa lưu dấu chân trên đá lạnh."),
        (1261, "Phù Hỏa Điểu", "Khi mở lá phù, người giữ ấn nghe tiếng chim gáy trong lửa."),
        (1447, "Khăn Hồng Liên", "Khăn dệt từ tơ sen mọc giữa lòng hồ dung nham."),
    ],
    "tho": [
        (531, "Trọng Giáp Sơn Môn", "Các phiến đá đan bằng dây da từng che ngực người gác đèo."),
        (253, "Quần Hộ Sơn", "Đai đất nung giữ chắc hai vạt giáp khi người mang xuống dốc."),
        (26, "Găng Nham Thạch", "Bụi đá mịn lấp đầy các kẽ găng sau mỗi buổi luyện quyền."),
        (32, "Hài Thạch Trụ", "Mũi giày bọc đá núi bám chắc vào những bậc thềm đã mòn."),
        (1078, "Tinh Thạch Địa Mạch", "Trong lòng đá hiện rõ những mạch sáng dẫn về chân núi."),
        (1230, "Miện Vầng Địa Nhật", "Vầng sáng trên trán vẽ lại quỹ đạo mặt trời quanh đỉnh thiêng."),
    ],
    "loi": [
        (241, "Giáp Lôi Vân", "Hai đường bạc trên ngực áo dẫn tia chớp về tâm ấn."),
        (655, "Quần Chớp Tím", "Lớp vải tím lách tách mỗi khi đôi chân chuyển thế."),
        (657, "Hộ Uyển Lôi Đình", "Sét chạy dọc các khớp ngón tay rồi tụ lại giữa lòng bàn tay."),
        (660, "Hài Tốc Lôi", "Khóa giày bật ra một tia lửa ngắn ở bước lấy đà."),
        (1060, "Nhẫn Thiên Lôi", "Các rãnh hình răng cưa giữ tiếng sấm của cơn mưa đầu hạ."),
        (1574, "Cánh Bão Quang", "Đôi cánh kết từ muôn sợi điện sáng giữa tầng mây giông."),
    ],
    "am_anh": [
        (650, "Giáp Dạ Uyên", "Hốc ngọc giữa ngực áo hút lấy ánh đèn của kẻ tuần đêm."),
        (653, "Quần Mực Đêm", "Vải nhuộm mực tím tan vào bóng tối dưới mái hiên."),
        (176, "Găng Tàng Ảnh", "Lớp da sẫm màu giấu ánh kim của khóa tay trong đêm."),
        (180, "Hài Vô Thanh", "Đế nhung nuốt tiếng bước chân trên nền gạch vỡ."),
        (1284, "Phù Trăng Khuyết", "Những nét mực ẩn trên lá bùa chỉ hiện ra dưới trăng tàn."),
        (1149, "Cánh Quạ Mù Sương", "Bầy quạ canh cổng u minh đã để lại mỗi con một chiếc lông."),
    ],
    "trieu_hoan": [
        (152, "Áo Dẫn Linh", "Nếp gấp nơi cổ áo là chỗ ngủ của một tinh linh nhỏ."),
        (1051, "Quần Khế Ước", "Mỗi đường chỉ trên gấu quần ghi tên một linh thú đồng hành."),
        (1027, "Trượng Gọi Hồn", "Tiếng vòng đồng trên đầu trượng dẫn lối cho những linh hồn lạc đường."),
        (658, "Hài Dấu Thú", "Dưới dấu chân người đôi khi còn in một dấu chân thú nhỏ."),
        (1283, "Sổ Danh Linh", "Những trang giấy cũ tự lật đến tên bạn đồng hành khi được gọi."),
        (1111, "Cánh Sứ Giả", "Đôi cánh của linh điểu mở lối giữa hai bờ cõi mộng."),
    ],
}

BANNED = re.compile(
    r"\b(?:rada[r]?|capsule|capsun|tau|dau than|ngoc rong|goku|vegeta|piccolo|pico|fide|"
    r"cell|buu|saiya[nm]?|name[ck]|nam ec|namc|xayda|xay da|may do|kinh|sung|xe|"
    r"mu bao hiem|vai 3 lo|3 lo|nro|dragon ball|dragonball|dbz|kame\w*|kaio|calic|tron|"
    r"robot|android|laser|sieu nhan|phi thuyen|may bay|van bay|cong nghe|vip|porata|"
    r"hat mit|pokemon|dracula|ma bu|mabu|bulma|frieza|teamobi|galick|masenko|xen bo hung)\b"
)


def banned(text):
    normalized = unicodedata.normalize("NFD", text.casefold().replace("đ", "d"))
    plain = "".join(c for c in normalized if not unicodedata.combining(c))
    return BANNED.search(re.sub(r"[\W_]+", " ", plain))


def inspect(path):
    """Reject missing, corrupt, tiny, flat or nearly invisible artwork."""
    if not path.is_file() or not path.stat().st_size:
        return False
    try:
        with Image.open(path) as image:
            if image.format != "PNG" or not (12 <= min(image.size) <= max(image.size) <= 512):
                return False
            image.verify()
        with Image.open(path) as image:
            rgba = np.asarray(image.convert("RGBA"))
        mask = rgba[:, :, 3] >= 128
        y, x = mask.nonzero()
        if len(x) < 80 or min(np.ptp(x), np.ptp(y)) < 10:
            return False
        pixels = rgba[mask, :3]
        return len(set(map(bytes, pixels))) >= 6 and np.ptp(pixels.mean(axis=1)) >= 50
    except (OSError, SyntaxError, ValueError, Image.DecompressionBombError):
        return False


def select():
    rows = json.loads((RAW / "ItemTemplates.json").read_text(encoding="utf-8-sig"))
    source = {row["id"]: row for row in rows}
    icons = {source_icon(row) for row in rows}
    available = {int(p.stem) for p in RAW.glob("*.png") if p.stem.isdigit() and p.stat().st_size}
    usable = {i for i in icons & available if inspect(RAW / f"{i}.png")}
    print(f"{len(rows)} templates, {len(icons & available)} nonempty source icons, "
          f"{len(usable)} pass image checks")
    used = set()
    for row_index, element in enumerate(ELEMENTS):
        for column, (old_id, name, description) in enumerate(PACK[element]):
            row = source[old_id]
            icon = source_icon(row)
            if icon not in usable or icon in used or banned(f"{row['name']} {row['description']}"):
                raise ValueError(f"Source {old_id} failed review. Recheck the selection.")
            if column < 4 and row["type"] != column and not (column == 0 and row["type"] == 32
                                                             or column == 2 and old_id in (1304, 1027)):
                raise ValueError(f"Source {old_id} changed type")
            used.add(icon)
            yield row_index, column, old_id, icon, name, description


# A point buys 10 HP, 10 KI, 1 attack or 1 armor. Each role spends the same
# budget across all eight elements. The final point expresses element affinity.
AFFINITY = ("armor", "hp", "ki", "attack", "armor", "attack", "attack", "ki")
WEIGHTS = (("armor", "hp"), ("hp", "armor"), ("attack", "ki"),
           ("ki", "hp"), ("ki", "attack"), ("hp", "ki"))
BUDGET = {"common": 4, "rare": 6, "epic": 9, "legendary": 12}


def stats(row, col):
    primary, secondary = WEIGHTS[col]
    points = BUDGET[TIERS[col]]
    values = dict(hp=0, ki=0, attack=0, armor=0)
    values[primary] = points - 1 - points // 3
    values[secondary] = points // 3
    values[AFFINITY[row]] += 1
    values["hp"] *= 10
    values["ki"] *= 10
    return values


def prepare(original, old_id):
    # These source tiles have stray opaque pixels on their bottom/right atlas edges.
    right, bottom = {176: (3, 3), 180: (1, 1), 658: (2, 2), 660: (2, 2)}.get(old_id, (0, 0))
    cropped = original.crop((0, 0, original.width - right, original.height - bottom))
    pixels = np.array(cropped.convert("RGBA"))
    mask = pixels[:, :, 3] >= 128
    # Blend absolute luminance and local rank to retain details on very light/dark items.
    luma = pixels[mask, :3] @ np.array([.2126, .7152, .0722])
    values, inverse, count = np.unique(luma, return_inverse=True, return_counts=True)
    ranks = (np.cumsum(count) - count * .5) / len(luma)
    low, high = np.percentile(values[inverse], [3, 97])
    stretch = np.clip((values - low) / max(high - low, 1), 0, 1)
    gray = np.rint(255 * (.55 * ranks + .45 * stretch)).astype(np.uint8)
    pixels[mask, :3] = gray[inverse, None]
    return Image.fromarray(pixels)


def build():
    items, mapping = [], {}
    for row, col, old_id, icon, name, desc in select():
        element = ELEMENTS[row]
        code = f"{element}_{ROLES[col]}"
        item = dict(id=8001 + 6 * row + col, code=code, name=name,
                    slot="head" if old_id == 1230 else SLOTS[col], element=element,
                    rarity=TIERS[col], iconPath=f"assets/icons/{code}.png", partId=-1,
                    stats=stats(row, col), description=desc)
        with Image.open(RAW / f"{icon}.png") as original:
            result = render(prepare(original, old_id), 32, 128, element, item["rarity"])
        result.save(OUT / item["iconPath"])
        mapping[str(old_id)] = dict(id=item["id"], code=code, icon=icon, iconPath=item["iconPath"])
        items.append(item)
    for name, content in [("items", {"items": items}), ("id_map", mapping)]:
        (OUT / f"data/{name}.json").write_text(
            json.dumps(content, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")


def font(size, bold=False):
    for family in ("DejaVuSans-Bold.ttf" if bold else "DejaVuSans.ttf",
                   "arialbd.ttf" if bold else "arial.ttf"):
        try:
            return ImageFont.truetype(family, size)
        except OSError:
            pass
    raise RuntimeError("Install DejaVu Sans or Arial for Vietnamese labels")


def preview(items):
    width, left, top, step, height = 1664, 188, 178, 242, 208
    sheet = Image.new("RGB", (width, top + 8 * height + 32), "#0C111D")
    draw = ImageDraw.Draw(sheet)
    ink, muted = "#F2F3FB", "#AFBBD0"
    title, medium, small, label = font(32, True), font(19, True), font(15), font(16, True)
    draw.text((35, 25), "Ma Pháp Huyễn Giới", font=title, fill=ink)
    draw.text((37, 74), "BỘ TRANG BỊ    /    48 MÓN    •    8 HỆ    •    32 PX × 4", font=small, fill=muted)
    for i, (key, text) in enumerate(zip(BUDGET, ("Thường", "Hiếm", "Sử thi", "Huyền thoại"))):
        x = width - 675 + i * 158
        draw.rectangle((x, 50, x + 11, 61), RARITIES[key])
        draw.text((x + 21, 44), text, font=label, fill=ink)
    for c, text in enumerate(COLUMNS):
        x = left + c * step
        draw.text((x + 117, 143), text, font=medium, fill=ink, anchor="mm")
        draw.line((x + 3, top - 9, x + step - 10, top - 9), RARITIES[TIERS[c]], width=3)
    for r, name in enumerate(LABELS):
        color = RAMPS[ELEMENTS[r]][3]
        y = top + r * height
        draw.text((36, y + 72), f"0{r+1}", font=small, fill=muted)
        draw.text((35, y + 98), name, font=medium, fill=color)
        draw.line((36, y + 134, 110, y + 134), RAMPS[ELEMENTS[r]][2], width=3)
        for c in range(6):
            item = items[r * 6 + c]
            cx = left + c * step + 117
            draw.rounded_rectangle((cx-115, y, cx+115, y+198), radius=10, fill="#1B2537")
            with Image.open(OUT / item["iconPath"]) as image:
                icon = image.resize((128, 128), Image.Resampling.NEAREST)
            sheet.paste(icon, (cx-64, y+9), icon)
            draw.text((cx, y+155), item["name"], font=label, fill=ink, anchor="mm")
            draw.text((cx, y+179), f"{item['id']}  {item['code']}", font=small, fill=muted, anchor="mm")
    sheet.save(OUT / "preview_grid.png")


def fields(source, model):
    block = re.search(rf"(?:class|struct) {model}\s*{{([^}}]*)}}", source).group(1)
    return {key.strip(): kind for kind, names in re.findall(r"public (\w+(?:\[\])?) ([^;]+);", block)
            for key in names.split(",")}


def verify():
    schema = (CATALOG / "CharacterData.cs").read_text(encoding="utf-8")
    definitions = fields(schema, "CharacterItem")
    stats_fields = fields(schema, "ItemStats")
    assert fields(schema, "ItemList") == {"items": "CharacterItem[]"}
    raw = (OUT / "data/items.json").read_text(encoding="utf-8")
    assert not banned(raw), banned(raw)
    catalog = json.loads(raw)
    mapping = json.loads((OUT / "data/id_map.json").read_text(encoding="utf-8"))
    assert set(catalog) == {"items"}
    items = catalog["items"]
    assert len(items) == len(mapping) == len({v["icon"] for v in mapping.values()}) == 48
    assert len({i["id"] for i in items}) == len({i["code"] for i in items}) == 48
    assert Counter(i["element"] for i in items) == {e: 6 for e in ELEMENTS}
    assert {i["slot"] for i in items} == {"body", "leg", "head", "weapon", "costume"}
    assert set((OUT / "assets/icons").glob("*.png")) == {OUT / i["iconPath"] for i in items}
    formats = {"int": int, "string": str, "ItemStats": dict}
    unique = set()
    for index, item in enumerate(items):
        row, col = divmod(index, 6)
        entry = mapping[str(PACK[ELEMENTS[row]][col][0])]
        assert all(item[k] == entry[k] for k in ("id", "code", "iconPath"))
        assert set(item) == definitions.keys()
        assert all(type(item[k]) is formats[v] for k, v in definitions.items())
        values = item["stats"]
        assert set(values) == stats_fields.keys()
        assert all(type(values[k]) is formats[v] and 0 <= values[k] < 2**31 for k, v in stats_fields.items())
        assert item["rarity"] == TIERS[col] and item["element"] == ELEMENTS[row]
        assert (values["hp"] + values["ki"]) / 10 + values["attack"] + values["armor"] == BUDGET[TIERS[col]]
        with Image.open(OUT / item["iconPath"]) as icon:
            assert (icon.format, icon.mode, icon.size) == ("PNG", "RGBA", (32, 32))
            assert set(np.unique(np.asarray(icon.getchannel("A")))) == {0, 255}
            tint = ImageColor.getrgb(RARITIES[item["rarity"]])
            assert icon.getpixel((31, 0)) == (*tint, 255)
            pixels = np.array(icon)
            rgb = pixels[:, :, :3]
            fill = np.zeros((32, 32), dtype=bool)
            for color in RAMPS[item["element"]]:
                fill |= (rgb == ImageColor.getrgb(color)).all(axis=2)
            assert len(np.unique(rgb[fill], axis=0)) >= 3, item["code"]
            expanded = np.array(Image.fromarray(fill.astype("uint8")).filter(ImageFilter.MaxFilter(3)))
            assert np.array_equal((rgb == ImageColor.getrgb(OUTLINE)).all(axis=2), (expanded > 0) & ~fill)
            unique.add(icon.tobytes())
    assert len(unique) == 48
    return items


if __name__ == "__main__":
    if not __debug__:
        raise SystemExit("Run without -O to enable verification")
    for folder in ("data", "assets/icons"):
        (OUT / folder).mkdir(parents=True, exist_ok=True)
    build()
    checked = verify()
    preview(checked)
    print("Verified 48 unique RGBA icons, tints, outlines, stats and catalog fields. Banned matches: 0")
    for idx, label_text in enumerate(LABELS):
        print(label_text, " | ".join(i["name"] for i in checked[idx*6:idx*6+6]))
    print(OUT / "preview_grid.png")
