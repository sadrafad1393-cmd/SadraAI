# SADRA AR BATTLE - Godot Android build

This folder contains the Godot 4.8 game source archive split into two Base64 text parts:
- `source.tar.gz.b64`
- `source.part3.b64`

The GitHub Actions workflow at `.github/workflows/sadra-ar-battle-android.yml` joins and extracts these parts, installs Godot 4.8 plus Android export templates, validates the project, and attempts to export an arm64 Android debug APK.

The workflow artifact is named `SADRA-AR-BATTLE-Android-APK`. A successful workflow run is required before an APK can be considered ready. The current game prototype uses virtual energy-orb targets; it does not implement real-world person tracking or ARCore camera/plane tracking.


## Android camera background prototype

The Android export pipeline now adds a rear-camera background using Godot 4.8 CameraServer/CameraFeed and requests the Android camera permission at runtime. If the device exposes a camera feed, the 3D game is rendered over the live camera image.

This is **camera passthrough only**. It does not provide ARCore motion tracking, plane detection, world anchors, or stable placement of objects in the physical room. Google's current ARCore device list includes Galaxy A15 5G but does not list Galaxy A15 4G, so full ARCore tracking is not promised on the user's Galaxy A15 4G. The APK must still be installed and tested on a physical device to confirm camera access and rendering.
