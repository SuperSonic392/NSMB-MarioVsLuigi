using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterBase : MonoBehaviour
{
    private PlayerController _player;

    public PlayerController Player
    {
        get
        {
            if (_player)
                return _player;
            else
                return null;
        }
        private set => _player = value;
    }

    private PlayerInputController _input;

    public PlayerInputController Input
    {
        get
        {
            if (_input)
                return _input;
            else
                return null;
        }
        private set => _input = value;
    }
    public PlayerStats stats;

    private void Awake()
    {
        _player = GetComponent<PlayerController>();
        _input = GetComponent<PlayerInputController>();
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