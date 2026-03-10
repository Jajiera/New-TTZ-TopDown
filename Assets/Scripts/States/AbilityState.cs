using UnityEngine;

public class AbilityState : IState
{
    private readonly PlayerController player;
    private readonly int abilityIndex;

    private float timer;
    private SO_Ability abilityData;

    private Vector3 abilityDirection;
    private bool[] hitDone;

    public AbilityState(PlayerController player, int index)
    {
        this.player = player;
        abilityIndex = index;
    }

    public AbilityState(PlayerController player, SO_Ability ability)
    {
        this.player = player;
        abilityData = ability;
        abilityIndex = -1;
    }

    public void Enter()
    {
        timer = 0f;

        if (abilityData == null)
        {
            if (player.Stats != null && player.Stats.specialAbilities != null && abilityIndex >= 0 && abilityIndex < player.Stats.specialAbilities.Length)
                abilityData = player.Stats.specialAbilities[abilityIndex];
        }

        if (abilityData == null)
        {
            player.ChangeState(new MoveState(player));
            return;
        }

        // Snapshot direction
        abilityDirection = player.GetActionDirection();

        if (abilityData.rotateToActionDirection)
            player.transform.rotation = Quaternion.LookRotation(abilityDirection);

        player.animator.applyRootMotion = abilityData.useRootMotion;
        if (!string.IsNullOrWhiteSpace(abilityData.animationTriggerName))
            player.animator.SetTrigger(abilityData.animationTriggerName);

        hitDone = abilityData.hits != null ? new bool[abilityData.hits.Length] : null;

        // Ultimate starts/resets Melting.
        if (abilityData.slot == AbilitySlot.Ultimate)
            player.RefreshMelting();
    }

    public void Execute()
    {
        if (abilityData == null)
            return;

        timer += Time.deltaTime;

        // Melting: follow direction (optional)
        if (player.IsMelting && abilityData.followActionDirectionInMelting)
        {
            abilityDirection = player.GetActionDirection();
            if (abilityData.rotateToActionDirection)
                player.transform.rotation = Quaternion.LookRotation(abilityDirection);
        }

        // Manual movement (only if NO root motion)
        if (!abilityData.useRootMotion && abilityData.useForwardMovement)
        {
            player.controller.Move(
                abilityDirection *
                abilityData.forwardMovement *
                Time.deltaTime
            );
        }

        // Hits
        if (abilityData.hits != null && abilityData.hits.Length > 0)
        {
            for (int i = 0; i < abilityData.hits.Length; i++)
            {
                if (hitDone != null && hitDone[i])
                    continue;

                AbilityHit hit = abilityData.hits[i];
                if (timer >= hit.time)
                {
                    player.ApplyAbilityHit(abilityData, hit, abilityDirection);
                    if (hitDone != null) hitDone[i] = true;
                }
            }
        }

        string nextInput = player.Buffer.PeekInput();

        // Cancel rule: Dash
        if (abilityData.isCancelableByDash && nextInput == "Dodge")
        {
            player.Buffer.ConsumeInput();
            player.StartAbilityCooldown(abilityData.slot, abilityData.cooldown);
            player.ChangeState(new DashState(player));
            return;
        }

        // Chain into next combo step (same slot input)
        if (abilityData.nextComboAbility != null && abilityData.comboWindow > 0f)
        {
            float chainStart = Mathf.Max(0f, abilityData.attackDuration - abilityData.comboWindow);
            if (timer >= chainStart)
            {
                string expected = SlotToInput(abilityData.slot);
                if (!string.IsNullOrEmpty(expected) && nextInput == expected)
                {
                    player.Buffer.ConsumeInput();
                    player.ChangeState(new AbilityState(player, abilityData.nextComboAbility));
                    return;
                }
            }
        }

        // Natural end
        if (timer >= abilityData.attackDuration)
        {
            player.StartAbilityCooldown(abilityData.slot, abilityData.cooldown);
            player.SpawnMeltingExtraIfAny(abilityData);
            player.ChangeState(new MoveState(player));
        }
    }

    public void Exit()
    {
        player.animator.applyRootMotion = false;
    }

    private static string SlotToInput(AbilitySlot slot)
    {
        switch (slot)
        {
            case AbilitySlot.Ability1: return "Ability1";
            case AbilitySlot.Ability2: return "Ability2";
            case AbilitySlot.Ability3: return "Ability3";
            case AbilitySlot.Ultimate: return "Ultimate";
            default: return null;
        }
    }
}
