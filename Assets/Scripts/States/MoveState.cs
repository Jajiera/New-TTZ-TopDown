using UnityEngine;

public class MoveState : IState
{
    private PlayerController player;

    public MoveState(PlayerController player)
    {
        this.player = player;
    }

    public void Enter()
    {
        player.comboIndex = 0;
    }
    public void Execute()
    {
        // 1. MOVIMIENTO
        Vector3 moveDir = new Vector3(player.moveInput.x, 0f, player.moveInput.y).normalized;
        player.lastMoveDirection = moveDir;
        float targetSpeed = moveDir.magnitude > 0.1f ? 1f : 0f;
        float speed = moveDir.magnitude;
        
        if (moveDir.magnitude > 0.1f)
        {
            player.lastMoveDirection = moveDir;
            player.controller.Move(moveDir * player.Stats.moveSpeed * Time.deltaTime);
            //player.animator.SetFloat("Speed", 1f);
            player.animator.SetFloat("Speed", speed);
            // ROTACIÓN HACIA DIRECCIÓN DE MOVIMIENTO
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            player.transform.rotation = Quaternion.Slerp(
                player.transform.rotation,
                targetRot,
                player.Stats.rotationSpeed * Time.deltaTime
            );
        }
        else if (moveDir.magnitude < 0.1f)
        {
            player.animator.SetFloat("Speed", 0f);
        }

        // 3. TRANSICIONES
        string nextInput = player.Buffer.ConsumeInput();

        if (nextInput == "Attack") player.ChangeState(new AttackState(player));
        else if (nextInput == "Ability1") player.ChangeState(new AbilityState(player, 0));
        else if (nextInput == "Ability2") player.ChangeState(new AbilityState(player, 1));
        else if (nextInput == "Dodge") player.ChangeState(new DashState(player));
    }

    public void Exit() { }
}