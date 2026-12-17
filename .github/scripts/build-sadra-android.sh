#!/usr/bin/env bash
set -euo pipefail

PROJECT_DIR="$GITHUB_WORKSPACE/SADRA_AR_BATTLE_GODOT/build-src"
GODOT_VERSION="4.8-stable"
GODOT_TEMPLATES_VERSION="4.8.stable"

echo "Installing Android SDK packages..."
sdkmanager --install 'platform-tools' 'platforms;android-36' 'build-tools;36.1.0' 'cmdline-tools;latest' 'ndk;29.0.14206865' 'cmake;3.22.1'

echo "Restoring Godot project..."
mkdir -p "$PROJECT_DIR"
cat SADRA_AR_BATTLE_GODOT/source.tar.gz.b64 SADRA_AR_BATTLE_GODOT/source.part3.b64 | base64 --decode > "$RUNNER_TEMP/sadra-source.tar.gz"
tar -xzf "$RUNNER_TEMP/sadra-source.tar.gz" -C "$PROJECT_DIR"
test -f "$PROJECT_DIR/project.godot"

echo "Adding Android rear-camera background mode..."
mkdir -p "$PROJECT_DIR/scripts"
cp .github/scripts/ar_camera_bootstrap.gd "$PROJECT_DIR/scripts/ar_camera_bootstrap.gd"
python3 .github/scripts/patch_ar_camera.py "$PROJECT_DIR"

# Android export requires ETC2/ASTC import support. Add the project setting inside [rendering].
python3 - "$PROJECT_DIR/project.godot" <<'PY'
from pathlib import Path
import re, sys
p = Path(sys.argv[1])
s = p.read_text(encoding="utf-8")
key = "textures/vram_compression/import_etc2_astc"
line = key + "=true"
# Remove any previous misplaced or duplicate form of this setting.
s = re.sub(r"(?m)^\s*(?:rendering/)?textures/vram_compression/import_etc2_astc\s*=.*\n?", "", s)
if "[rendering]" in s:
    s = s.replace("[rendering]", "[rendering]\n" + line, 1)
else:
    s += "\n[rendering]\n" + line + "\n"
p.write_text(s, encoding="utf-8")
print("Enabled rendering/" + key)
PY

echo "Downloading Godot $GODOT_VERSION..."
mkdir -p "$RUNNER_TEMP/godot" "$HOME/.local/share/godot/export_templates/$GODOT_TEMPLATES_VERSION"
curl -fL --retry 3 "https://github.com/godotengine/godot/releases/download/$GODOT_VERSION/Godot_v4.8-stable_linux.x86_64.zip" -o "$RUNNER_TEMP/godot/godot.zip"
unzip -q "$RUNNER_TEMP/godot/godot.zip" -d "$RUNNER_TEMP/godot/bin"
GODOT_BIN="$(find "$RUNNER_TEMP/godot/bin" -type f -name 'Godot_v4.8-stable_linux.x86_64' -print -quit)"
test -n "$GODOT_BIN"
chmod +x "$GODOT_BIN"

echo "Downloading Android export templates..."
curl -fL --retry 3 "https://github.com/godotengine/godot/releases/download/$GODOT_VERSION/Godot_v4.8-stable_export_templates.tpz" -o "$RUNNER_TEMP/godot/templates.tpz"
mkdir -p "$RUNNER_TEMP/godot/templates"
unzip -q "$RUNNER_TEMP/godot/templates.tpz" -d "$RUNNER_TEMP/godot/templates"
TEMPLATE_DIR="$(find "$RUNNER_TEMP/godot/templates" -mindepth 1 -type d -name templates -print -quit)"
test -n "$TEMPLATE_DIR"
cp -a "$TEMPLATE_DIR/." "$HOME/.local/share/godot/export_templates/$GODOT_TEMPLATES_VERSION/"
test -s "$HOME/.local/share/godot/export_templates/$GODOT_TEMPLATES_VERSION/android_debug.apk"
test -s "$HOME/.local/share/godot/export_templates/$GODOT_TEMPLATES_VERSION/android_release.apk"

echo "Configuring Godot Android SDK paths..."
mkdir -p "$HOME/.config/godot"
cat > "$HOME/.config/godot/editor_settings-4.tres" <<EOF
[gd_resource type="EditorSettings" format=3]
[resource]
export/android/android_sdk_path = "$ANDROID_HOME"
export/android/java_sdk_path = "$JAVA_HOME"
EOF

echo "Validating project..."
"$GODOT_BIN" --headless --editor --path "$PROJECT_DIR" --quit

echo "Exporting Android arm64 debug APK..."
mkdir -p "$PROJECT_DIR/build"
"$GODOT_BIN" --headless --path "$PROJECT_DIR" --export-debug 'Android' "$PROJECT_DIR/build/SADRA_AR_BATTLE-debug.apk"
test -s "$PROJECT_DIR/build/SADRA_AR_BATTLE-debug.apk"
echo "APK export completed."
