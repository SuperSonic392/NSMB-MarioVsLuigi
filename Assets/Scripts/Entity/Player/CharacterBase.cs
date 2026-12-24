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

    /// <summary>
    /// Decides whether the player is allowed to turn.
    /// </summary>
    public virtual bool CanTurn()
    {
        return true;
    }
}