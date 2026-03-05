using UnityEngine;

public class IdleState : IState
{
    private PlayerController player;

    public IdleState(PlayerController player)
    {
        this.player = player;
    }

    public void Enter()
    {
        player.animator.SetFloat("Speed", 0f);
        player.comboIndex = 0;
    }

    public void Execute()
    {

        string nextInput = player.Buffer.ConsumeInput();
        Vector3 moveDir = player.GetMoveInputDirection();
        
        // Transición a movimiento
        if (player.moveInput.magnitude > 0.1f)
        {
            Debug.Log("memuevo");
            player.ChangeState(new MoveState(player));
            return;
        }
        else if (nextInput == "Attack") player.ChangeState(new AttackState(player));
        else if (nextInput == "Ability1") player.ChangeState(new AbilityState(player, 0));
        else if (nextInput == "Ability2") player.ChangeState(new AbilityState(player, 1));
        else if (nextInput == "Dodge") player.ChangeState(new DashState(player)); 

    }

    public void Exit() { }
}