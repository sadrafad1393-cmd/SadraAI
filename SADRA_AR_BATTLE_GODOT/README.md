# SADRA AR BATTLE - Godot Android build

This folder contains the Godot 4.8 game source archive split into two Base64 text parts:
- `source.tar.gz.b64`
- `source.part3.b64`

The GitHub Actions workflow at `.github/workflows/sadra-ar-battle-android.yml` joins and extracts these parts, installs Godot 4.8 plus Android export templates, validates the project, and attempts to export an arm64 Android debug APK.

The workflow artifact is named `SADRA-AR-BATTLE-Android-APK`. A successful workflow run is required before an APK can be considered ready. The current game prototype uses virtual energy-orb targets; it does not implement real-world person tracking or ARCore camera/plane tracking.
