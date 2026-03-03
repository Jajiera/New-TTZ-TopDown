using UnityEngine;


[CreateAssetMenu(fileName = "NewAbility", menuName = "Combat/Ability")]
public class SO_Ability : ScriptableObject
{
    public bool useRootMotion;
    public bool useForwardMovement;
    public float forwardMovement;
    public bool rotateToActionDirection;
    public string animationTriggerName;
    public float damage;
    public float attackDuration;
    public float comboWindow = 0; // Tiempo para conectar el siguiente golpe [14]
    public bool isCancelableByDash = false;
}

