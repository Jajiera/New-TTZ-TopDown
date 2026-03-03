using UnityEngine;


public class AbilityState : IState
{
    private PlayerController player;
    private int abilityIndex;
    private float timer;
    private SO_Ability abilityData;

    private Vector3 abilityDirection;

    public AbilityState(PlayerController player, int index)
    {
        this.player = player;
        this.abilityIndex = index;
    }

    public void Enter()
    {
        timer = 0f;

        abilityData = player.Stats.specialAbilities[abilityIndex];

        // 🔥 SNAPSHOT DE DIRECCIÓN
        abilityDirection = player.GetActionDirection();

        // ROTACIÓN OPCIONAL
        if (abilityData.rotateToActionDirection)
        {
            player.transform.rotation = Quaternion.LookRotation(abilityDirection);
        }

        // ROOT MOTION ON/OFF
        player.animator.applyRootMotion = abilityData.useRootMotion;

        player.animator.SetTrigger(abilityData.animationTriggerName);

        player.Buffer.ConsumeInput();
    }

    public void Execute()
    {
        timer += Time.deltaTime;

        // MOVIMIENTO MANUAL (solo si NO hay root motion)
        if (!abilityData.useRootMotion && abilityData.useForwardMovement)
        {
            player.controller.Move(
                abilityDirection *
                abilityData.forwardMovement *
                Time.deltaTime
            );
        }

        // FIN DE LA HABILIDAD
        if (timer >= abilityData.attackDuration)
        {
            player.ChangeState(new MoveState(player));
        }
    }

    public void Exit()
    {
        player.animator.applyRootMotion = false;
    }
}
