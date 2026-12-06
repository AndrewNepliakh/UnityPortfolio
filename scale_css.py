from pathlib import Path
import re

SCALE = 2 / 3

root = Path("UnityPortfolio")

files = sorted(root.glob("Components/**/*.razor.css"))
files.append(root / "wwwroot/app.css")


def scale_value(match):
    value = float(match.group(1))

    if abs(value) <= 2:
        return match.group(0)

    scaled = round(value * SCALE)
    return f"{scaled:g}px"


for file in files:
    original = file.read_text(encoding="utf-8")
    result = re.sub(r"(-?\d+(?:\.\d+)?)px\b", scale_value, original)

    if original != result:
        file.write_text(result, encoding="utf-8")
        print(f"Scaled: {file}")