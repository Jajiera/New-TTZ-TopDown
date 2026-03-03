using UnityEngine;

[CreateAssetMenu(fileName = "NewAttack", menuName = "Combat/Attack")]
public class SO_Attack : ScriptableObject // Funciona como un contenedor de datos estáticos [13]
{
    public string animationTriggerName;
    public float damage;
    public float attackDuration;
    public float comboWindow; // Tiempo para conectar el siguiente golpe [14]
    public bool isCancelableByDash;
   


}