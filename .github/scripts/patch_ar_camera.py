#!/usr/bin/env python3
from pathlib import Path
import sys

project = Path(sys.argv[1])
godot_file = project / "project.godot"
preset_file = project / "export_presets.cfg"
script_file = project / "scripts" / "ar_camera_bootstrap.gd"

def upsert_setting(path: Path, section: str, key: str, value: str) -> None:
    lines = path.read_text(encoding="utf-8").splitlines()
    header = "[" + section + "]"
    try:
        start = lines.index(header)
    except ValueError:
        if lines and lines[-1].strip():
            lines.append("")
        lines.extend([header, key + "=" + value])
        path.write_text("\n".join(lines) + "\n", encoding="utf-8")
        return

    end = start + 1
    while end < len(lines) and not (lines[end].startswith("[") and lines[end].endswith("]")):
        end += 1

    for index in range(start + 1, end):
        if lines[index].split("=", 1)[0].strip() == key:
            lines[index] = key + "=" + value
            break
    else:
        lines.insert(end, key + "=" + value)

    path.write_text("\n".join(lines) + "\n", encoding="utf-8")

if not script_file.is_file():
    raise SystemExit("Camera bootstrap script was not copied into the Godot project.")

upsert_setting(godot_file, "autoload", "ARCameraBootstrap", '"*res://scripts/ar_camera_bootstrap.gd"')
upsert_setting(preset_file, "preset.0.options", "permissions/camera", "true")

check_project = godot_file.read_text(encoding="utf-8")
check_preset = preset_file.read_text(encoding="utf-8")
assert "ARCameraBootstrap=" in check_project
assert "permissions/camera=true" in check_preset
print("Enabled Android camera permission and camera-background autoload.")
