using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class Fighter : NetworkBehaviour
{
    const float Cooldown = 0.4f;
    public static Fighter Local, Remote;
    public NetworkVariable<Vector3> Head = new(writePerm: NetworkVariableWritePermission.Owner);
    public NetworkVariable<bool> Ready = new(writePerm: NetworkVariableWritePermission.Owner);
    public NetworkVariable<int> Health = new(100), Kills = new(), Deaths = new();
    public NetworkVariable<double> MatchEnd = new();
    public NetworkVariable<Mode> Rules = new();
    float nextShot;

    public double TimeLeft => MatchEnd.Value - NetworkManager.ServerTime.Time;
    public bool Playing => MatchEnd.Value > 0 && TimeLeft > 0;

    public override void OnNetworkSpawn()
    {
        if (IsOwner) Local = this; else Remote = this;
        Health.OnValueChanged += OnHealth;
    }

    public override void OnNetworkDespawn()
    {
        Health.OnValueChanged -= OnHealth;
        if (Local == this) Local = null;
        if (Remote == this)
        {
            Remote = null;
            if (IsServer && Local && Local.IsSpawned && !NetworkManager.ShutdownInProgress) Local.MatchEnd.Value = 0;
        }
    }

    void OnHealth(int before, int after)
    {
        if (IsOwner && after < before) Game.I.Hurt(before - after);
    }

    void Update()
    {
        if (!IsSpawned) return;
        var arena = Game.I.Arena;
        if (IsOwner)
        {
            Ready.Value = Game.I.Calibrated;
            if (Ready.Value && Camera.main) Head.Value = arena.InverseTransformPoint(Camera.main.transform.position);
        }
        else transform.position = arena.TransformPoint(Head.Value + Vector3.down * 0.7f);
        bool show = !IsOwner && Game.I.Calibrated && Ready.Value && Health.Value > 0;
        foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = show;
    }

    public void StartMatch(Mode mode)
    {
        if (!IsServer || !Remote || !Ready.Value || !Remote.Ready.Value || Playing) return;
        double end = NetworkManager.ServerTime.Time + MatchRules.Duration(mode);
        foreach (var f in new[] { Local, Remote })
        {
            f.StopAllCoroutines();
            f.Health.Value = 100; f.Kills.Value = 0; f.Deaths.Value = 0;
            f.Rules.Value = mode; f.MatchEnd.Value = end;
        }
    }

    [Rpc(SendTo.Server)]
    public void FireRpc(Vector3 direction, RpcParams p = default)
    {
        if (p.Receive.SenderClientId != OwnerClientId) return;
        if (!Playing || Health.Value <= 0 || Time.time < nextShot) return;
        nextShot = Time.time + Cooldown;
        var target = OwnerClientId == Local.OwnerClientId ? Remote : Local;
        if (!target || target.Health.Value <= 0) return;
        if (!MatchRules.HitsBody(Head.Value, direction, target.Head.Value)) return;
        int damage = MatchRules.Damage(Rules.Value, Kills.Value);
        if (damage <= 0) return;
        target.Health.Value = Mathf.Max(0, target.Health.Value - damage);
        HitRpc();
        if (target.Health.Value > 0) return;
        Kills.Value++; target.Deaths.Value++;
        if (MatchRules.EndsMatch(Rules.Value, Kills.Value, Deaths.Value))
            MatchEnd.Value = target.MatchEnd.Value = NetworkManager.ServerTime.Time;
        else target.StartCoroutine(target.Respawn());
    }

    [Rpc(SendTo.Owner)] void HitRpc() => Game.I.HitConfirmed();
    IEnumerator Respawn() { yield return new WaitForSeconds(3); Health.Value = 100; }
}