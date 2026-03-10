using System;
using UnityEngine;

public enum AbilityHitShape
{
    Box = 0,
    Sphere = 1,
}

[Serializable]
public struct AbilityHit
{
    [Tooltip("Seconds since ability start to execute this hit.")]
    public float time;

    public AbilityHitShape shape;

    [Header("Box")]
    public Vector3 boxSize;

    [Tooltip("Forward offset from the character (meters).")]
    public float forwardOffset;

    [Header("Sphere")]
    public float radius;

    [Header("Damage")]
    [Tooltip("Multiplies SO_Ability.damage for this hit.")]
    public float damageMultiplier;

    [Header("Launch / Launched Bonus")]
    [Tooltip("If true, marks targets as launched for launchedDuration seconds (requires a LaunchedStatus on the target to be queryable).")]
    public bool markLaunched;
    public float launchedDuration;

    [Tooltip("If > 1, deals extra damage against launched targets.")]
    public float extraDamageVsLaunchedMultiplier;

    [Header("Damage Over Time (Optional)")]
    [Tooltip("If > 0, applies a DOT to the hit targets.")]
    public float dotTotalDamage;
    public float dotDuration;
    public int dotTicks;
}
