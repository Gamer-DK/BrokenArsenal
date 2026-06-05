using UnityEngine;
using UnityEngine.InputSystem;
public class ControllerInput : BaseInput
{
    public override Vector2 GetRawAxes()
    {
        rawAxesInputValue = Gamepad.current.leftStick.ReadValue();//Code van AI (wist niet van de UnityEngine.InputSystem)
        return rawAxesInputValue.normalized;
    }
    public override bool IsSelectKeyDown() => Gamepad.current.buttonNorth.isPressed;
}


