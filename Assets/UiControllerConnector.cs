using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UiControllerConnector : MonoBehaviour
{
    public RectTransform sprites;
    public GameObject template;
    public Image graphic;
    public InputDevice device;
    public float fidgetBuffer_left;
    public float fidgetBuffer_right;

    public void AssignDevice(InputDevice device)
    {
        Debug.Log("Device connected: " + device.displayName);
        this.device = device;
        template.SetActive(false);
        graphic.gameObject.SetActive(true);
        sprites.localScale = Vector3.one * .75f;
    }

    private void Update() // fidget :3
    {
        fidgetBuffer_left = Mathf.Max(0, fidgetBuffer_left - Time.deltaTime);
        fidgetBuffer_right = Mathf.Max(0, fidgetBuffer_right - Time.deltaTime);
        bool left = false;
        bool right = false;
        if (this.device != null)
        {
            if (device is Gamepad gamepad) 
            {
                left = (gamepad.leftShoulder.wasPressedThisFrame || gamepad.leftTrigger.wasPressedThisFrame);
                right = (gamepad.rightShoulder.wasPressedThisFrame || gamepad.rightTrigger.wasPressedThisFrame);
            }
            else if (device == Keyboard.current)
            {
                left = Keyboard.current.qKey.wasPressedThisFrame;
                right = Keyboard.current.eKey.wasPressedThisFrame;
            }
        }

        if (left)
        {
            fidgetBuffer_left = 0.25f;
        }
        else if (right)
        {
            fidgetBuffer_right = 0.25f;
        }

        //sprites.rotation = Quaternion.Lerp(sprites.rotation, Quaternion.identity, Time.deltaTime * 15);
        sprites.localScale = Vector3.Lerp(sprites.localScale, Vector3.one, Time.deltaTime * 15);

        bool leftFidget = fidgetBuffer_left > 0;
        bool rightFidget = fidgetBuffer_right > 0;

        if (leftFidget && rightFidget)
        {
            sprites.localScale = Vector3.one * 1.125f;
            //sprites.rotation = Quaternion.Euler(0, 0, 0);
            fidgetBuffer_left = 0;
            fidgetBuffer_right = 0;
        }
        else if (left)
        {
            sprites.localScale = Vector3.one * 1.0625f;
            //sprites.rotation = Quaternion.Euler(0, 0, 5);
        }
        else if (right)
        {
            sprites.localScale = Vector3.one * 1.0625f;
            //sprites.rotation = Quaternion.Euler(0, 0, -5);
        }
    }
}
