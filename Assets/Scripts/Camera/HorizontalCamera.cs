using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HorizontalCamera : MonoBehaviour 
{
    private static HorizontalCamera _instance;
    public static HorizontalCamera Instance {
        get {
            if (_instance)
                return _instance;

            if (SceneManager.GetActiveScene().buildIndex >= 2)
                _instance = FindObjectOfType<HorizontalCamera>();

            return _instance;
        }
        private set => _instance = value;
    }
    public static float OFFSET_TARGET = 0f;
    public static float OFFSET_VELOCITY, OFFSET = 0f;
    public Camera ourCamera;
    
    public bool renderToTextureIfAvailable = true;
    private static readonly float orthoSize = 3.5f;

    void Start() {
        ourCamera = GetComponent<Camera>();
        AdjustCamera();
    }
     
    private void Update() {
        OFFSET = Mathf.SmoothDamp(OFFSET, OFFSET_TARGET, ref OFFSET_VELOCITY, 1f);
        AdjustCamera();
        ourCamera.targetTexture = renderToTextureIfAvailable && Settings.Instance.ndsResolution && SceneManager.GetActiveScene().buildIndex != 0 
            ? GlobalController.Instance.ndsTexture 
            : null;
    }

    private void AdjustCamera() {
#if UNITY_EDITOR
        ourCamera.orthographicSize = orthoSize + OFFSET;
#else
        float aspect = ourCamera.aspect;
        double size = orthoSize + OFFSET;
        // double size = orthographicSize;
        // Credit: https://forum.unity.com/threads/how-to-calculate-horizontal-field-of-view.16114/#post-2961964
        double aspectReciprocals = 1d / aspect;
        ourCamera.orthographicSize = Mathf.Min((float) size, (float) (size * (16d/9d) * aspectReciprocals));
#endif
    }
}
