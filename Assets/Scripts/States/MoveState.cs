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
        player.animator.SetFloat("Speed", 4f);
        player.comboIndex = 0;
    }
    public void Execute()
    {
        // 1. MOVIMIENTO
        Vector3 moveDir = new Vector3(player.moveInput.x, 0f, player.moveInput.y).normalized;
        Vector3 targetVelocity = moveDir * player.Stats.moveSpeed;
        float targetSpeed = moveDir.magnitude > 0.1f ? 1f : 0f;
        string nextInput = player.Buffer.ConsumeInput();

        float accelRate = (moveDir.sqrMagnitude > 0.01f)
       ? player.Stats.acceleration
       : player.Stats.deceleration;

        // Interpolar velocidad
        player.currentVelocity = Vector3.MoveTowards(
            player.currentVelocity,
            targetVelocity,
            accelRate * Time.deltaTime
        );

         player.controller.Move(player.currentVelocity * Time.deltaTime);
         float normalizedSpeed = player.currentVelocity.magnitude / player.Stats.moveSpeed;
         player.animator.SetFloat("Speed", normalizedSpeed);

        // ROTACIÓN HACIA DIRECCIÓN DE MOVIMIENTO
        if (moveDir.magnitude > 0.1f)
        {
            player.lastMoveDirection = moveDir;
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            player.transform.rotation = Quaternion.Slerp(
                player.transform.rotation,
                targetRot,
                player.Stats.rotationSpeed * Time.deltaTime
            );
        }
        if (moveDir.sqrMagnitude < 0.01f && player.currentVelocity.sqrMagnitude < 0.01f)
        {
            player.ChangeState(new IdleState(player));
            return;
        }

        // 3. TRANSICIONES

        if (nextInput == "Attack") player.ChangeState(new AttackState(player));
        else if (nextInput == "Ability1") player.ChangeState(new AbilityState(player, 0));
        else if (nextInput == "Ability2") player.ChangeState(new AbilityState(player, 1));
        else if (nextInput == "Dodge") player.ChangeState(new DashState(player));
    }

    public void Exit() {
    }
}