
/*public class IdleState : IState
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
        // Transición a MoveState si detectamos movimiento
        if (player.moveInput.magnitude > 0.1f)
        {
            player.ChangeState(new MoveState(player));
            return;
        }

        // Manejo de inputs de combate desde quietud
        string nextInput = player.Buffer.ConsumeInput();
        if (!string.IsNullOrEmpty(nextInput))
        {
            if (nextInput == "Attack") player.ChangeState(new AttackState(player));
            else if (nextInput == "Dash") player.ChangeState(new DashState(player));
        }

    }

    public void Exit() { }
}*/