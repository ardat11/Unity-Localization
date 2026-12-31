import json
import os
import re
from pathlib import Path

manifest = json.loads(Path("package.json").read_text(encoding="utf-8"))
if manifest["name"] != "com.ardat11.localization":
    raise SystemExit("Unexpected UPM package name")

version = manifest["version"]
number = r"(?:0|[1-9][0-9]*)"
if not re.fullmatch(rf"{number}\.{number}\.{number}", version):
    raise SystemExit("Use a stable MAJOR.MINOR.PATCH version without leading zeros")

if os.getenv("GITHUB_REF_TYPE") == "tag" and os.getenv("GITHUB_REF_NAME") != f"v{version}":
    raise SystemExit(f"Release tag must match package.json exactly: v{version}")

for sample in manifest.get("samples", []):
    if not Path(sample["path"]).is_dir():
        raise SystemExit(f"Missing sample: {sample['path']}")
print(f"{manifest['name']} {version}")
