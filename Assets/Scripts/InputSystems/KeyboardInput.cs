using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem.Controls;

public class KeyboardInput : BaseInput
{
    [SerializeField] KeyControl selectKey = Keyboard.current.enterKey;
    public override Vector2 GetRawAxes()
    {
        rawAxesInputValue.x = (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed ? 1f : 0f) +
                  (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed ? -1f : 0f);//Code van AI (kwam bij als extratje met de ContollerInput)
        rawAxesInputValue.y = (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed ? 1f : 0f) +
              (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed ? -1f : 0f);
        return rawAxesInputValue.normalized;
    }
    public override bool IsSelectKeyDown() => selectKey.isPressed;
}