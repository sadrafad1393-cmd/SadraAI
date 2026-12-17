using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR.ARFoundation;

public static class SadraSetup
{
    [MenuItem("Sadra/Create Duel Scene")]
    static void Create()
    {
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.sadra.arbattle");
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 });
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Fighter";
        body.transform.localScale = new Vector3(0.5f, 0.65f, 0.35f);
        body.AddComponent<NetworkObject>();
        body.AddComponent<Fighter>();
        var prefab = PrefabUtility.SaveAsPrefabAsset(body, "Assets/Fighter.prefab");
        Object.DestroyImmediate(body);
        new GameObject("AR Session", typeof(ARSession), typeof(ARInputManager));
        var origin = new GameObject("XR Origin").AddComponent<XROrigin>();
        var offset = new GameObject("Offset");
        offset.transform.SetParent(origin.transform);
        var cam = new GameObject("Camera", typeof(Camera), typeof(AudioListener), typeof(ARCameraManager), typeof(ARCameraBackground));
        cam.tag = "MainCamera";
        cam.transform.SetParent(offset.transform);
        var c = cam.GetComponent<Camera>();
        c.clearFlags = CameraClearFlags.SolidColor;
        c.nearClipPlane = 0.1f;
        var driver = cam.AddComponent<TrackedPoseDriver>();
        driver.positionInput = new InputActionProperty(new InputAction("pos", binding: "<HandheldARInputDevice>/devicePosition", expectedControlType: "Vector3"));
        driver.rotationInput = new InputActionProperty(new InputAction("rot", binding: "<HandheldARInputDevice>/deviceRotation", expectedControlType: "Quaternion"));
        origin.Camera = c;
        origin.CameraFloorOffsetObject = offset;
        new GameObject("Light").AddComponent<Light>().type = LightType.Directional;
        var net = new GameObject("Network");
        var transport = net.AddComponent<UnityTransport>();
        net.AddComponent<NetworkManager>().NetworkConfig = new NetworkConfig { NetworkTransport = transport, PlayerPrefab = prefab };
        new GameObject("Game").AddComponent<Game>();
        EditorSceneManager.SaveScene(scene, "Assets/Duel.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Duel.unity", true) };
    }
}