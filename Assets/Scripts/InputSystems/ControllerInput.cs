using UnityEngine;
using UnityEngine.InputSystem;
public class ControllerInput : MonoBehaviour, IInput
{
    public Vector2 GetRawAxes()
    {
        Vector2 rawAxesInputValue = Gamepad.current.leftStick.ReadValue();//Code van AI (wist niet van de UnityEngine.InputSystem)
        return rawAxesInputValue.normalized;
    }
    public bool IsSelectKeyDown() => Gamepad.current.buttonNorth.isPressed;
}


