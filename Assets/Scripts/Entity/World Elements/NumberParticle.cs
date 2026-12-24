using System.Collections;

using UnityEngine;
using TMPro;

public class NumberParticle : MonoBehaviour {

    public TMP_Text text;

    public void LateUpdate()
    {
       transform.parent.localScale = Vector3.one * (HorizontalCamera.Instance.ourCamera.orthographicSize / 3.5f) * 3;
    }

    public void ApplyColor(Color color) {

        text.ForceMeshUpdate();
        MeshRenderer mr = GetComponentsInChildren<MeshRenderer>()[1];
        MaterialPropertyBlock mpb = new();
        mpb.SetColor("_Color", color);
        mr.SetPropertyBlock(mpb);
    }

    public void Kill() {
        Destroy(transform.parent.gameObject);
    }
}