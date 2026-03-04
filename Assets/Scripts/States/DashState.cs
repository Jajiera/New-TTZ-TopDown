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

        dashDirection = player.GetMoveInputDirection();

        player.transform.rotation = Quaternion.LookRotation(dashDirection);

        player.animator.SetTrigger("Dodge");
    }
    /*public void Enter()
    {
        player.animator.applyRootMotion = false;

        timer = 0f;
        player.Buffer.ConsumeInput();

        // Calcula la dirección de dash desde el input de movimiento
        Vector3 inputDir = new Vector3(player.moveInput.x, 0f, player.moveInput.y);
        if (inputDir.sqrMagnitude > 0.01f)
        {
            dashDirection = inputDir.normalized;
        }
        else
        {
            // Si no hay input, usa la última dirección de movimiento
            dashDirection = player.lastMoveDirection;
        }

        // Opcional: orienta al personaje hacia dashDirection
        if (dashDirection != Vector3.zero)
        {
            player.transform.rotation = Quaternion.LookRotation(dashDirection);
        }

        player.animator.SetTrigger("Dodge");
    }*/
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