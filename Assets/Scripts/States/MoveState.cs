using UnityEngine;

public class MoveState : IState
{
    private readonly PlayerController player;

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
        // 1. Movimiento
        Vector3 moveDir = new Vector3(player.moveInput.x, 0f, player.moveInput.y).normalized;
        Vector3 targetVelocity = moveDir * player.Stats.moveSpeed;

        float accelRate = (moveDir.sqrMagnitude > 0.01f)
            ? player.Stats.acceleration
            : player.Stats.deceleration;

        player.currentVelocity = Vector3.MoveTowards(
            player.currentVelocity,
            targetVelocity,
            accelRate * Time.deltaTime
        );

        player.controller.Move(player.currentVelocity * Time.deltaTime);
        float normalizedSpeed = player.currentVelocity.magnitude / player.Stats.moveSpeed;
        player.animator.SetFloat("Speed", normalizedSpeed);

        // 2. Rotacion hacia direccion de movimiento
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

        // 3. Transiciones (usar Peek + Consume solo si vamos a transicionar)
        string nextInput = player.Buffer.PeekInput();
        if (nextInput == null) return;

        if (nextInput == "Attack")
        {
            player.Buffer.ConsumeInput();
            player.ChangeState(new AttackState(player));
            return;
        }

        if (nextInput == "Ability1" && player.CanUseAbilitySlot(AbilitySlot.Ability1))
        {
            player.Buffer.ConsumeInput();
            player.TryStartAbilitySlot(AbilitySlot.Ability1);
            return;
        }

        if (nextInput == "Ability2" && player.CanUseAbilitySlot(AbilitySlot.Ability2))
        {
            player.Buffer.ConsumeInput();
            player.TryStartAbilitySlot(AbilitySlot.Ability2);
            return;
        }

        if (nextInput == "Ability3" && player.CanUseAbilitySlot(AbilitySlot.Ability3))
        {
            player.Buffer.ConsumeInput();
            player.TryStartAbilitySlot(AbilitySlot.Ability3);
            return;
        }

        if (nextInput == "Ultimate" && player.CanUseAbilitySlot(AbilitySlot.Ultimate))
        {
            player.Buffer.ConsumeInput();
            player.TryStartAbilitySlot(AbilitySlot.Ultimate);
            return;
        }

        if (nextInput == "Dodge")
        {
            player.Buffer.ConsumeInput();
            player.ChangeState(new DashState(player));
            return;
        }
    }

    public void Exit() { }
}
