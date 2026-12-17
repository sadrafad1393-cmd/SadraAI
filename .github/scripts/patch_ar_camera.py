#!/usr/bin/env python3
from pathlib import Path
import re
import sys

project = Path(sys.argv[1])
godot_file = project / "project.godot"
preset_file = project / "export_presets.cfg"
script_file = project / "scripts" / "ar_camera_bootstrap.gd"

def upsert_setting(path: Path, section: str, key: str, value: str) -> None:
    data = path.read_text(encoding="utf-8")
    pattern = re.compile(r"(?ms)^\\[" + re.escape(section) + r"\\][ \\t]*\\n(.*?)(?=^\\[|\\Z)")
    match = pattern.search(data)
    if match:
        body = match.group(1)
        setting = re.compile(r"(?m)^" + re.escape(key) + r"\\s*=.*$")
        if setting.search(body):
            body = setting.sub(key + "=" + value, body)
        else:
            body = body.rstrip() + "\\n" + key + "=" + value + "\\n"
        data = data[:match.start(1)] + body + data[match.end(1):]
    else:
        data = data.rstrip() + "\\n\\n[" + section + "]\\n" + key + "=" + value + "\\n"
    path.write_text(data, encoding="utf-8")

if not script_file.is_file():
    raise SystemExit("Camera bootstrap script was not copied into the Godot project.")

upsert_setting(godot_file, "autoload", "ARCameraBootstrap", '"*res://scripts/ar_camera_bootstrap.gd"')
upsert_setting(preset_file, "preset.0.options", "permissions/camera", "true")

check_project = godot_file.read_text(encoding="utf-8")
check_preset = preset_file.read_text(encoding="utf-8")
assert "ARCameraBootstrap=" in check_project
assert "permissions/camera=true" in check_preset
print("Enabled Android camera permission and camera-background autoload.")
