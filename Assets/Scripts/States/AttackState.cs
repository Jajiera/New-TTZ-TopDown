using UnityEngine;

public class AttackState : IState
{
    private readonly PlayerController player;
    private SO_Attack currentAttack;
    private float timer;
    private Vector3 attackDirection;

    public AttackState(PlayerController player) { this.player = player; }

    public void Enter()
    {
        // 1. Obtener ataque del SO (Dependiendo del indice del combo)
        currentAttack = player.Stats.basicCombo[player.comboIndex];
        attackDirection = player.GetActionDirection();
        player.transform.rotation = Quaternion.LookRotation(attackDirection);
        player.animator.SetFloat("Speed", 0f);
        player.animator.SetTrigger(currentAttack.animationTriggerName);

        timer = 0;
        player.lastAttackTime = Time.time;

        // 2. Incrementar indice ciclicamente
        player.comboIndex = (player.comboIndex + 1) % player.Stats.basicCombo.Length;
    }

    public void Execute()
    {
        timer += Time.deltaTime;
        string nextInput = player.Buffer.PeekInput();

        // Cancel: Dash
        if (currentAttack.isCancelableByDash && nextInput == "Dodge")
        {
            player.Buffer.ConsumeInput();
            player.ChangeState(new DashState(player));
            return;
        }

        // Cancel: Abilities (if ready)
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

        // Encadenamiento (Combo basico)
        if (nextInput == "Attack" && timer > currentAttack.attackDuration * 0.7f)
        {
            player.Buffer.ConsumeInput();
            player.lastAttackTime = Time.time;
            player.actionDirection = player.GetActionDirection();
            player.ChangeState(new AttackState(player));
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
