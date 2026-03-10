using UnityEngine;

[CreateAssetMenu(fileName = "NewAbility", menuName = "Combat/Ability")]
public class SO_Ability : ScriptableObject
{
    [Header("Slot / Cooldown")]
    public AbilitySlot slot = AbilitySlot.Ability1;

    [Tooltip("Cooldown in seconds applied when the ability (or ability chain) ends.")]
    public float cooldown = 3f;

    [Header("Animation / Movement")]
    public bool useRootMotion;
    public bool useForwardMovement;
    public float forwardMovement;
    public bool rotateToActionDirection;
    public string animationTriggerName;

    [Header("Timing")]
    public float attackDuration;

    [Tooltip("Time window (seconds) near the end to chain into nextComboAbility when pressing the same slot input.")]
    public float comboWindow = 0f;

    public bool isCancelableByDash = false;

    [Header("Damage")]
    public float damage;

    [Header("Hits")]
    [Tooltip("Timed hits. If empty, the ability will only play animation/movement.")]
    public AbilityHit[] hits;

    [Header("Combo (Optional)")]
    [Tooltip("If set, pressing the same slot input within comboWindow will chain into this ability.")]
    public SO_Ability nextComboAbility;

    [Header("Melting")]
    [Tooltip("If true, during Melting this ability will continuously follow action direction instead of using a snapshot at Enter().")]
    public bool followActionDirectionInMelting = false;

    [Tooltip("Optional prefab to spawn when the ability ends, only if the player is in Melting. Useful for fire-X projectile / burning area.")]
    public GameObject meltingExtraPrefab;
    public Vector3 meltingExtraLocalOffset;
    public float meltingExtraLifetime = 2f;
}
