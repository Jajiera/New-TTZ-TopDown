using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "Combat/Character Stats")]
public class SO_CharacterStats : ScriptableObject
{
    [Range(10, 100)]
    public int maxLife;
    public float moveSpeed;
    public float dashSpeed;
    public float dashDuration;
    public float rotationSpeed;
    public float acceleration = 12f;
    public float deceleration = 18f;

    public SO_Attack[] basicCombo;

    [Tooltip("Ordered as: [0]=Ability1, [1]=Ability2, [2]=Ability3, [3]=Ultimate. Ability1 can chain via SO_Ability.nextComboAbility.")]
    public SO_Ability[] specialAbilities;
}
