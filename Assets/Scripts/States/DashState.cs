using UnityEngine;

public class DashState : IState
{
    private PlayerController player;
    private float timer;
    private Vector3 dashDirection;

    public DashState(PlayerController player)
    {
        this.player = player;
    }

    public void Enter()
    {
        player.animator.applyRootMotion = true;

        timer = 0f;

        player.Buffer.ConsumeInput();

        dashDirection = player.GetActionDirection();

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

        string nextInput = player.Buffer.ConsumeInput();

        if (nextInput == "Ability1")
        {
            player.ChangeState(new AbilityState(player, 0));
            return;
        }

        if (nextInput == "Ability2")
        {
            player.ChangeState(new AbilityState(player, 1));
            return;
        }

        if (nextInput == "Attack" && player.comboIndex >= 2)
        {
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