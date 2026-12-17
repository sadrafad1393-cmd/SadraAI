# Camera background mode

The Android build pipeline enables rear-camera passthrough with Godot CameraServer and Environment.BG_CAMERA_FEED. Android camera permission is declared in the export preset and requested at runtime. This is a camera background prototype only: no ARCore tracking, plane detection, or world anchors are included. The generated APK needs physical-device testing.
