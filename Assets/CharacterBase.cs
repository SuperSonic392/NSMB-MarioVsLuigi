using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterBase : MonoBehaviour
{
    private PlayerController player;
    private PlayerInputController input;
    public PlayerStats stats;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
        input = GetComponent<PlayerInputController>();
    }

    /// <summary>
    /// Called when the player dies.
    /// </summary>
    public virtual void OnDie()
    {

    }

    /// <summary>
    /// Called when the player spawns initially or respawns after death.
    /// </summary>
    public virtual void OnSpawn() 
    {

    }

    /// <summary>
    /// Called every tick.
    /// </summary>
    public virtual void OnFixedUpdate()
    {

    }

    /// <summary>
    /// Called when the player presses their Character Action bind.
    /// </summary>
    public virtual void OnAbilityUsed()
    {

    }

    /// <summary>
    /// Decides whether the player is allowed to jump.
    /// </summary>
    public virtual bool CanJump()
    {
        return true;
    }

    /// <summary>
    /// Decides whether the player is allowed to run.
    /// </summary>
    public virtual bool CanRun()
    {
        return true;
    }
}

[System.Serializable]
[CreateAssetMenu]
public class PlayerStats : ScriptableObject
{
    public float slowriseGravity = 0.85f, normalGravity = 2.5f, flyingGravity = 0.8f, flyingTerminalVelocity = 1.25f, drillVelocity = 7f, groundpoundTime = 0.25f, groundpoundVelocity = 10, blinkingSpeed = 0.25f, terminalVelocity = -7f, jumpVelocity = 6.25f, megaJumpVelocity = 16f, launchVelocity = 12f, wallslideSpeed = -4.25f, giantStartTime = 1.5f, soundRange = 10f, slopeSlidingAngle = 12.5f, pickupTime = 0.5f;
    public float propellerLaunchVelocity = 6, propellerFallSpeed = 2, propellerSpinFallSpeed = 1.5f, propellerSpinTime = 0.75f, propellerDrillBuffer, heightSmallModel = 0.42f, heightLargeModel = 0.82f;

    public int WALK_STAGE = 1, RUN_STAGE = 3, STAR_STAGE = 4;
    public float[] SPEED_STAGE_MAX = { 0.9375f, 2.8125f, 4.21875f, 5.625f, 8.4375f };
    public float SPEED_SLIDE_MAX = 7.5f;
    public float[] SPEED_STAGE_ACC = { 0.131835975f, 0.06591802875f, 0.05859375f, 0.0439453125f, 1.40625f };
    public float[] WALK_TURNAROUND_ACC = { 0.0659179686f, 0.146484375f, 0.234375f };
    public float BUTTON_RELEASE_DEC = 0.0659179686f;
    public float SKIDDING_THRESHOLD = 4.6875f;
    public float SKIDDING_DEC = 0.17578125f;
    public float SKIDDING_STAR_DEC = 1.40625f;

    public float WALLJUMP_HSPEED = 4.21874f;
    public float WALLJUMP_VSPEED = 6.4453125f;

    public float KNOCKBACK_DEC = 0.131835975f;

    public float[] SPEED_STAGE_SPINNER_MAX = { 1.12060546875f, 2.8125f };
    public float[] SPEED_STAGE_SPINNER_ACC = { 0.1318359375f, 0.06591796875f };

    public float[] SPEED_STAGE_MEGA_ACC = { 0.46875f, 0.0805664061f, 0.0805664061f, 0.0805664061f, 0.0805664061f };
    public float[] WALK_TURNAROUND_MEGA_ACC = { 0.0769042968f, 0.17578125f, 0.3515625f };

    public float TURNAROUND_THRESHOLD = 2.8125f;
    public float TURNAROUND_ACC = 0.46875f;

    public float[] BUTTON_RELEASE_ICE_DEC = { 0.00732421875f, 0.02471923828125f, 0.02471923828125f, 0.02471923828125f, 0.02471923828125f };
    public float SKIDDING_ICE_DEC = 0.06591796875f;
    public float WALK_TURNAROUND_ICE_ACC = 0.0439453125f;

    public float SLIDING_45_ACC = 0.2197265625f;
    public float SLIDING_22_ACC = 0.087890625f;
    public float RunningMaxSpeed => SPEED_STAGE_MAX[RUN_STAGE];
    public float WalkingMaxSpeed => SPEED_STAGE_MAX[WALK_STAGE];
}