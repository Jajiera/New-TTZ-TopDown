using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "Combat/Character Stats")]
public class SO_CharacterStats : ScriptableObject
{
    [Range(10, 100)] // El atributo Range pone un deslizador en el Inspector [8]
    public int maxLife;
    public float moveSpeed;
    public float dashSpeed;
    public float dashDuration;
    public float rotationSpeed;
    public float acceleration = 12f;
    public float deceleration = 18f;
    public SO_Attack[] basicCombo; // Arreglo con los 4 golpes del combo [15]
    public SO_Ability[] specialAbilities; // 4 Habilidades
}
