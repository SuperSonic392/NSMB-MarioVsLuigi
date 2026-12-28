using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NSMB.Utils;

public class PlayerTether : MonoBehaviour
{
    public PlayerController con;
    public PlayerTether tetheredTo;
    public float restLength, tension;

    public Transform particleTarget, ringSmall, ringBig;
    public ParticleBeam beam;

    public Vector2 force;
    private void Awake()
    {
        con = GetComponent<PlayerController>();
    }

    private void Start()
    {
        beam.startPoint = particleTarget;
        foreach(PlayerController ply in FindObjectsOfType<PlayerController>())
        {
            if (ply == con)
                continue;
            if (ply.team != con.team)
                continue;
            tetheredTo = ply.tether;
            beam.endPoint = tetheredTo.particleTarget;
            beam.ps.Play();
            return;
        }
    }

    public bool holding = false;
    public void Tick()
    {
        CheckHolding();
        Attract();
    }
    private void LateUpdate()
    {
        if (con.AnimationController.largeModel.activeSelf)
        {
            particleTarget.position = ringBig.position;
        }
        else
        {
            particleTarget.position = ringSmall.position;
        }
    }

    public void CheckHolding()
    {
        holding = con.crouching && con.running && con.onGround && Mathf.Abs(con.body.velocity.x) < 0.1f;
    }

    public void Attract()
    {
        if (holding || tetheredTo == null || tetheredTo.con.dead)
        {
            force = Vector2.zero;
            return;
        }

        if (Utils.WrappedDistance(con.body.position, tetheredTo.con.body.position) > restLength)
        {
            Vector2 target = (Vector2)Utils.UnwrapWorldLocation(tetheredTo.con.body.position, con.body.position);

            Vector2 diff = target - con.body.position;
            Vector2 dir = diff.normalized;

            force = (dir * (diff.magnitude - restLength)) * tension;
            con.body.velocity += force;
        }
    }
}
