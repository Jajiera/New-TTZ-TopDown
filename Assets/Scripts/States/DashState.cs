using UnityEngine;

public class DashState : IState
{
    private readonly PlayerController player;
    private float timer;
    private Vector3 dashDirection;

    public DashState(PlayerController player)
    {
        this.player = player;
    }

    public void Enter()
    {
        player.animator.applyRootMotion = true;
        player.animator.SetFloat("Speed", 0f);
        timer = 0f;

        dashDirection = player.GetMoveInputDirection();
        player.transform.rotation = Quaternion.LookRotation(dashDirection);

        player.animator.SetTrigger("Dodge");
    }

    public void Execute()
    {
        timer += Time.deltaTime;

        player.controller.Move(
            dashDirection *
            player.Stats.dashSpeed *
            Time.deltaTime
        );

        string nextInput = player.Buffer.PeekInput();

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

        if (nextInput == "Attack" && player.comboIndex >= 2)
        {
            player.Buffer.ConsumeInput();
            player.ChangeState(new AttackState(player));
            return;
        }

        if (timer >= player.Stats.dashDuration)
        {
            player.ChangeState(new MoveState(player));
        }
    }

    public void Exit() { }
}
