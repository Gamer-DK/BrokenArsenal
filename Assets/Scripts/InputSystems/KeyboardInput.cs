using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class KeyboardInput : MonoBehaviour , IInput
{
    [SerializeField] KeyControl selectKey = Keyboard.current.enterKey;
    [SerializeField] Vector2  rawAxesInputValue = Vector2.zero;
    public Vector2 GetRawAxes()
    {
        rawAxesInputValue.x = (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed ? 1f : 0f) +
                  (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed ? -1f : 0f);//Code van AI (kwam bij als extratje met de ContollerInput)
        rawAxesInputValue.y = (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed ? 1f : 0f) +
              (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed ? -1f : 0f);
        return rawAxesInputValue.normalized;
    }
    public bool IsSelectKeyDown() => selectKey.isPressed;
}