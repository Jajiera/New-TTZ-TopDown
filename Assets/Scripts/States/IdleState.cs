using UnityEngine;

public class IdleState : IState
{
    private readonly PlayerController player;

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
        // Transicion a movimiento
        if (player.moveInput.magnitude > 0.1f)
        {
            player.ChangeState(new MoveState(player));
            return;
        }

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
