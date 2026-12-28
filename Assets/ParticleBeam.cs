using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NSMB.Utils;

public class ParticleBeam : MonoBehaviour
{
    public Transform startPoint;
    public Transform endPoint;

    public ParticleSystem ps;
    private ParticleSystem.ShapeModule shape;

    void Awake()
    {
        ps = GetComponent<ParticleSystem>();
        shape = ps.shape;
    }

    void Update()
    {
        if (startPoint == null || endPoint == null) return;

        Vector3 start = startPoint.position;
        Vector3 end = Utils.UnwrapWorldLocation(endPoint.position, start);

        // Position at midpoint
        Vector3 direction = end - start;
        float distance = direction.magnitude;
        Vector3 midpoint = start + direction * 0.5f;

        transform.position = midpoint;

        // Rotate to face direction
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }

        // Stretch the cube shape along its Z axis
        // Box shape uses scale (X, Y, Z)
        Vector3 shapeScale = shape.scale;
        shapeScale.z = distance;
        shape.scale = shapeScale;
    }
}