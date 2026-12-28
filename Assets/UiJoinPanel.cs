using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class UiJoinPanel : MonoBehaviour
{
    public UiControllerConnector[] connectors;

    public GameObject backgroundPanel, nextPanel, lastPanel;

    private void OnEnable()
    {
        if(GlobalController.playerInputDevices != null)
        {
            MainMenuManager.Instance.OpenMainMenu();
            return;
        }
        backgroundPanel?.SetActive(false);
        lastPanel?.SetActive(false);
        nextPanel?.SetActive(false);
    }

    void Update()
    {
        foreach (Gamepad device in Gamepad.all)
        {
            if (!IsDeviceUsed(device))
            {
                if ((device.leftShoulder.isPressed && device.rightShoulder.isPressed) || (device.leftTrigger.isPressed && device.rightTrigger.isPressed))
                {
                    var freeConnector = GetFreeConnector();
                    if (freeConnector != null)
                    {
                        freeConnector.AssignDevice(device);
                    }
                    break;
                }
            }
            else
            {
                if (device.startButton.wasPressedThisFrame)
                {
                    Confirm();
                }
            }
        }
        if (!IsDeviceUsed(Keyboard.current))
        {
            if ((Keyboard.current.qKey.isPressed && Keyboard.current.eKey.isPressed))
            {
                var freeConnector = GetFreeConnector();
                if (freeConnector != null)
                {
                    freeConnector.AssignDevice(Keyboard.current);
                }
            }
        }
        else
        {
            if (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame) //I didn't have to include the numpad one but why the hell not
            {
                Confirm();
            }
        }
    }
    private void Confirm()
    {
        if (GetFreeConnector() != null)
            return;

        if(GlobalController.playerInputDevices == null)
        {
            GlobalController.playerInputDevices = new();
        }
        GlobalController.playerInputDevices.Clear();
        foreach (var conn in connectors)
        {
            GlobalController.playerInputDevices.Add(conn.device);
        }
        MainMenuManager.Instance.OpenMainMenu();
    }
    private bool IsDeviceUsed(InputDevice device)
    {
        foreach (var playerInput in connectors)
        {
            if (playerInput.device == device)
            {
                return true;
            }
        }
        return false;
    }

    UiControllerConnector GetFreeConnector()
    {
        foreach (var connector in connectors)
        {
            if (connector.device == null)
                return connector;
        }
        return null;
    }
}
