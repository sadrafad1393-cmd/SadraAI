using UnityEngine;

public enum Mode
{
    ClassicDuel, Elimination, GunGame, TeamDeathmatch, Survival,
    OneShot, Headshot, TimeAttack, LastStand, Practice
}

public static class MatchRules
{
    public static int Duration(Mode mode) => mode switch
    {
        Mode.Elimination => 240,
        Mode.Survival => 240,
        Mode.TimeAttack => 120,
        Mode.Practice => 0,
        _ => 180
    };

    public static int Damage(Mode mode, int kills, bool headshot = false) => mode switch
    {
        Mode.OneShot => 100,
        Mode.GunGame => kills == 0 ? 20 : kills == 1 ? 34 : 50,
        Mode.Headshot => headshot ? 100 : 10,
        Mode.Practice => 0,
        _ => 20
    };

    public static bool EndsMatch(Mode mode, int kills, int deaths = 0) => mode switch
    {
        Mode.Elimination => kills >= 1,
        Mode.GunGame => kills >= 3,
        Mode.TeamDeathmatch => kills >= 10,
        Mode.Survival => deaths >= 3,
        Mode.OneShot => kills >= 1,
        Mode.Headshot => kills >= 3,
        Mode.LastStand => kills >= 1,
        _ => false
    };

    public static bool HitsBody(Vector3 origin, Vector3 direction, Vector3 head)
    {
        if (!IsFinite(origin) || !IsFinite(direction) || !IsFinite(head)) return false;
        float sqr = direction.sqrMagnitude;
        if (sqr < 0.0001f) return false;
        var dir = direction / Mathf.Sqrt(sqr);
        var to = head + Vector3.down * 0.4f - origin;
        float along = Vector3.Dot(to, dir);
        return along >= 0f && along <= 30f &&
               (to - dir * along).sqrMagnitude <= 0.35f * 0.35f;
    }

    static bool IsFinite(Vector3 v) => IsFinite(v.x) && IsFinite(v.y) && IsFinite(v.z);
    static bool IsFinite(float f) => !float.IsNaN(f) && !float.IsInfinity(f);
}