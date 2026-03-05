using UnityEngine;

public class AttackState : IState
{
    private PlayerController player;
    private SO_Attack currentAttack;
    private float timer;
    private Vector3 attackDirection;

    public AttackState(PlayerController player) { this.player = player; }

    public void Enter()
    {

        //player.controller.Move(attackDirection * currentAttack.forwardMovement * Time.deltaTime);
        // 1. Obtener ataque del SO (Dependiendo del índice del combo) [20]
        currentAttack = player.Stats.basicCombo[player.comboIndex];
        attackDirection = player.GetActionDirection();
        player.transform.rotation = Quaternion.LookRotation(attackDirection);
        player.animator.SetFloat("Speed", 0f);
        player.animator.SetTrigger(currentAttack.animationTriggerName);

        timer = 0;
        player.lastAttackTime = Time.time;
        // 2. Incrementar índice cíclicamente [21]
        player.comboIndex = (player.comboIndex + 1) % player.Stats.basicCombo.Length;
        Debug.Log("Nueva dirección: " + player);
    }

    public void Execute()
    {
        timer += Time.deltaTime;
        string nextInput = player.Buffer.PeekInput();



        // Regla de cancelación: Dash o Habilidad en cualquier momento
        if (currentAttack.isCancelableByDash && nextInput == "Dodge")
        {
            player.Buffer.ConsumeInput(); // Leer el búfer de entradas [10]                                         
            player.ChangeState(new DashState(player));
            return;
        }
        if (nextInput == "Ability1" || nextInput == "Ability2")
        {
            player.Buffer.ConsumeInput(); // Leer el búfer de entradas [10]
            player.ChangeState(new AbilityState(player, 0));
            return;
        }

        // Regla de encadenamiento (Combo)
        if (nextInput == "Attack" && timer > currentAttack.attackDuration * 0.7f) // Permite encadenar pasada la mitad
        {
            player.Buffer.ConsumeInput(); // Leer el búfer de entradas [10]
            player.lastAttackTime = Time.time; // Guardar tiempo para la ventana de combo [22]
            player.actionDirection = player.GetActionDirection();//cambia la direccion del mouse
            player.ChangeState(new AttackState(player)); // Re-entrar al estado [19]
            return;
        }

        // Fin natural
        if (timer >= currentAttack.attackDuration)
        {
            player.ChangeState(new IdleState(player));
        }
    }

    public void Exit() { }
}