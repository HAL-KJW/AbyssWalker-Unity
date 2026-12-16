# 회색 배경 합성 + 균열 번짐 + 원화 비교 시트
import sys
import numpy as np
from PIL import Image, ImageFilter

raw, out_dir, concept = sys.argv[1], sys.argv[2], sys.argv[3]
BG = np.array([126, 126, 132], np.float32) / 255
outs = []
for v in ("Front", "Quarter45"):
    im = np.asarray(Image.open(f"{raw}/raw_{v}.png").convert("RGBA"), np.float32) / 255
    rgb, a = im[..., :3], im[..., 3:4]
    comp = rgb * a + BG * (1 - a)
    # 밝은 푸른 픽셀만 번지게
    m = np.clip((rgb[..., 2] - 0.70) / 0.3, 0, 1) * np.clip((rgb[..., 2] - rgb[..., 0]) / 0.15, 0, 1) * a[..., 0]
    mi = Image.fromarray((m * 255).astype(np.uint8))
    bl = (np.asarray(mi.filter(ImageFilter.GaussianBlur(8)), np.float32) / 255 * 0.7 +
          np.asarray(mi.filter(ImageFilter.GaussianBlur(3)), np.float32) / 255 * 0.6)
    comp = 1 - (1 - comp) * (1 - bl[..., None] * np.array([0.35, 0.6, 1.0]))
    img = Image.fromarray((np.clip(comp, 0, 1) * 255).astype(np.uint8))
    img.save(f"{out_dir}/TutorialPillar_Claude_{v}.png")
    outs.append(img)
w = sum(i.width for i in outs)
sheet = Image.new("RGB", (w, outs[0].height))
x = 0
for i in outs:
    sheet.paste(i, (x, 0)); x += i.width
c = Image.open(concept).convert("RGB")
c = c.resize((w, int(c.height * w / c.width)))
cmp_ = Image.new("RGB", (w, c.height + sheet.height))
cmp_.paste(c, (0, 0)); cmp_.paste(sheet, (0, c.height))
cmp_.save(f"{raw}/compare.png")
cmp_.resize((cmp_.width // 2, cmp_.height // 2)).save(f"{raw}/compare_small.png")
