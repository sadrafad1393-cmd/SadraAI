# SADRA AR BATTLE — development source

This is a Unity source project, not an APK. It preserves the camera background as a live AR camera feed and places virtual gameplay elements in the tracked scene. The visible real-world scene/person is not intentionally replaced with a 3D avatar.

The ten modes in this snapshot are rule-level prototypes, not ten finished, balanced modes. The current player target is a virtual AR anchor; it does not identify or track a real human body. Shared AR alignment, server-authoritative pose validation, complete weapons/ammo/reload, production UI, 3D assets, and two-device testing remain unfinished.

Video requirements carried forward: preserve the live camera image; overlay virtual gameplay in the room; do not replace the real friend with an avatar/filter; validate hits against the virtual target; show red screen-edge damage feedback.

Open with Unity 6 LTS plus Android Build Support. Resolve Packages, run Sadra > Create Duel Scene, configure ARCore and Unity Services Relay, run EditMode tests, then test on two ARCore Android phones.

A signed APK is not included. Building requires a licensed Unity editor/build environment and device validation.