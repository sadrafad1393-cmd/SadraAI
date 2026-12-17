using NUnit.Framework;
using UnityEngine;

public class MatchRulesTests
{
    static readonly Vector3 Target = new(0, 0.4f, 5);
    [Test] public void AimedShotHits() => Assert.IsTrue(MatchRules.HitsBody(Vector3.zero, Vector3.forward, Target));
    [Test] public void ShotAwayMisses() => Assert.IsFalse(MatchRules.HitsBody(Vector3.zero, Vector3.back, Target));
    [Test] public void NanNeverHits() => Assert.IsFalse(MatchRules.HitsBody(Vector3.zero, new Vector3(float.NaN, 0, 1), Target));
    [Test] public void InfinityNeverHits() => Assert.IsFalse(MatchRules.HitsBody(Vector3.zero, new Vector3(float.PositiveInfinity, 0, 1), Target));
    [Test] public void ZeroNeverHits() => Assert.IsFalse(MatchRules.HitsBody(Vector3.zero, Vector3.zero, Target));
    [Test] public void AllTenModesExist() => Assert.AreEqual(10, System.Enum.GetValues(typeof(Mode)).Length);
    [Test] public void ModeEndings()
    {
        Assert.IsFalse(MatchRules.EndsMatch(Mode.ClassicDuel, 10));
        Assert.IsTrue(MatchRules.EndsMatch(Mode.Elimination, 1));
        Assert.IsFalse(MatchRules.EndsMatch(Mode.GunGame, 2));
        Assert.IsTrue(MatchRules.EndsMatch(Mode.GunGame, 3));
        Assert.IsTrue(MatchRules.EndsMatch(Mode.TeamDeathmatch, 10));
        Assert.IsTrue(MatchRules.EndsMatch(Mode.Survival, 0, 3));
        Assert.IsTrue(MatchRules.EndsMatch(Mode.Headshot, 3));
    }
}