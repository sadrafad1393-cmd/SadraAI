using System;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class Game : MonoBehaviour
{
    public static Game I;
    public Transform Arena;
    public bool Calibrated;
    bool sameRoom = true, busy;
    string code = "", status = "Not connected";
    ISession session;
    float red, hit;
    Mode mode;
    Texture2D vignette;
    AudioSource audioSrc; AudioClip shot, hurt;

    void Awake()
    {
        I = this;
        Arena = new GameObject("Arena").transform;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Application.targetFrameRate = 30;
        vignette = new Texture2D(128, 128) { wrapMode = TextureWrapMode.Clamp };
        for (int x = 0; x < 128; x++)
            for (int y = 0; y < 128; y++)
            {
                float d = new Vector2(x / 63.5f - 1, y / 63.5f - 1).magnitude;
                vignette.SetPixel(x, y, new Color(0.7f, 0, 0, Mathf.SmoothStep(0, 1, (d - 0.6f) / 0.6f)));
            }
        vignette.Apply();
        audioSrc = gameObject.AddComponent<AudioSource>();
        shot = Tone(900, 0.08f); hurt = Tone(140, 0.2f);
    }

    static AudioClip Tone(float hz, float seconds)
    {
        var data = new float[(int)(44100 * seconds)];
        for (int i = 0; i < data.Length; i++)
            data[i] = Mathf.Sin(2 * Mathf.PI * hz * i / 44100) * 0.25f * (1f - (float)i / data.Length);
        var clip = AudioClip.Create("tone", data.Length, 1, 44100, false);
        clip.SetData(data, 0);
        return clip;
    }

    public void Hurt(int amount) { red = Mathf.Clamp01(red + amount / 40f); audioSrc.PlayOneShot(hurt); }
    public void HitConfirmed() => hit = 0.25f;
    async void Leave()
    {
        busy = true;
        try { if (session != null) await session.LeaveAsync(); }
        catch (Exception e) { Debug.LogWarning(e.Message); }
        session = null; Calibrated = false; busy = false; status = "Not connected";
    }

    void Update()
    {
        if (session != null && !busy && NetworkManager.Singleton != null && !NetworkManager.Singleton.IsListening) Leave();
        red = Mathf.MoveTowards(red, 0, Time.deltaTime * 0.8f);
        hit -= Time.deltaTime;
    }

    async void Connect(bool host)
    {
        busy = true; status = "Connecting...";
        try
        {
            if (UnityServices.State != ServicesInitializationState.Initialized) await UnityServices.InitializeAsync();
            if (!AuthenticationService.Instance.IsSignedIn) await AuthenticationService.Instance.SignInAnonymouslyAsync();
            session = host
                ? await MultiplayerService.Instance.CreateSessionAsync(new SessionOptions { MaxPlayers = 2 }.WithRelayNetwork())
                : await MultiplayerService.Instance.JoinSessionByCodeAsync(code.Trim().ToUpper());
            status = "Room " + session.Code;
        }
        catch (Exception e) { status = e.Message; }
        busy = false;
    }

    void Calibrate()
    {
        var cam = Camera.main.transform;
        var forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        float yaw = Quaternion.LookRotation(forward).eulerAngles.y;
        if (!sameRoom && !NetworkManager.Singleton.IsHost) yaw += 180;
        Arena.SetPositionAndRotation(cam.position + forward * 2 + Vector3.down * 1.4f, Quaternion.Euler(0, yaw, 0));
        Calibrated = true;
    }

    void OnGUI()
    {
        float s = Screen.height / 720f, w = Screen.width / s, h = 720;
        GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1));
        GUI.skin.label.fontSize = GUI.skin.button.fontSize = GUI.skin.textField.fontSize = 28;
        var me = Fighter.Local; var foe = Fighter.Remote;
        float low = me && me.Health.Value <= 30 ? 0.35f : 0;
        GUI.color = new Color(1, 1, 1, Mathf.Max(red, low));
        GUI.DrawTexture(new Rect(0, 0, w, h), vignette);
        GUI.color = Color.white;
        GUI.Label(new Rect(30, 20, 700, 90), status);
        if (!me)
        {
            GUI.enabled = !busy;
            if (GUI.Button(new Rect(30, 130, 320, 80), "Create room")) Connect(true);
            code = GUI.TextField(new Rect(30, 240, 320, 60), code, 8);
            if (GUI.Button(new Rect(30, 320, 320, 80), "Join with code")) Connect(false);
            GUI.enabled = true;
            return;
        }
        if (GUI.Button(new Rect(30, 80, 140, 50), "Leave") && !busy) Leave();
        if (ARSession.state != ARSessionState.SessionTracking)
        {
            GUI.Label(new Rect(30, 180, 900, 90), "AR tracking unavailable. Move the phone slowly in good light.");
            return;
        }
        if (!Calibrated)
        {
            sameRoom = GUI.Toggle(new Rect(30, 130, 400, 40), sameRoom, " We are in the same room");
            GUI.Label(new Rect(30, 180, 900, 90), sameRoom ? "Both: stand on the same spot, face the same way, then tap." : "Face a clear area, then tap.");
            if (GUI.Button(new Rect(30, 290, 320, 80), "Set arena")) Calibrate();
            return;
        }
        GUI.Label(new Rect(30, h - 80, 400, 50), $"Health {me.Health.Value}   Score {me.Kills.Value}");
        if (foe) GUI.Label(new Rect(w - 430, 20, 400, 50), $"Opponent {foe.Health.Value}   Score {foe.Kills.Value}");
        GUI.Label(new Rect(w / 2 - 8, h / 2 - 20, 40, 40), hit > 0 ? "X" : "+");
        if (me.Playing)
        {
            GUI.Label(new Rect(w / 2 - 40, 20, 100, 50), TimeSpan.FromSeconds(me.TimeLeft).ToString(@"m\:ss"));
            if (GUI.Button(new Rect(w - 250, h - 220, 200, 160), "FIRE") && me.Health.Value > 0)
            {
                audioSrc.PlayOneShot(shot);
                me.FireRpc(Arena.InverseTransformDirection(Camera.main.transform.forward));
            }
        }
        else if (me.MatchEnd.Value > 0 && foe)
        {
            int diff = me.Kills.Value - foe.Kills.Value;
            GUI.Label(new Rect(w / 2 - 60, 200, 300, 60), diff > 0 ? "VICTORY" : diff < 0 ? "DEFEAT" : "DRAW");
        }
        else GUI.Label(new Rect(w / 2 - 150, 200, 500, 60), foe && foe.Ready.Value ? "Ready" : "Waiting for opponent...");
        if (me.Playing || !foe || !foe.Ready.Value) return;
        if (!NetworkManager.Singleton.IsHost) { GUI.Label(new Rect(w / 2 - 150, 280, 500, 60), "Host starts the match"); return; }
        if (GUI.Button(new Rect(w / 2 - 160, 280, 320, 70), "Mode: " + mode))
            mode = (Mode)(((int)mode + 1) % System.Enum.GetValues(typeof(Mode)).Length);
        if (GUI.Button(new Rect(w / 2 - 160, 370, 320, 80), "Start")) me.StartMatch(mode);
    }
}