using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
public class InputManager : MonoBehaviour
{
    GameObject player;
    IInput input;
    public delegate void RawAxesInput(Vector2 input);
    public delegate void SelectInput();
    public event RawAxesInput OnRawAxesInput;
    public event SelectInput OnSelectInput;
    public void Initionalize(ObjectResolver resolver)
    {
        player = resolver.Resolve<PlayerMasterController>().gameObject;
        resolver.Register(this);
        StartCoroutine(UpdateInput());
    }
    private IEnumerator UpdateInput()
    {
        while (enabled && gameObject.activeInHierarchy)
        {
            UpdateInputSystem();
            OnRawAxesInput?.Invoke(input.GetRawAxes());
            if (input.IsSelectKeyDown())
                OnSelectInput?.Invoke();
            yield return null;
        }
    }
    private void UpdateInputSystem()
    {
        if(Gamepad.current != null && Gamepad.all.Count > 0)//Forgot how to check if keyboard or gamepad is found
            AddNewInputComponent(typeof(ControllerInput));
        else if(Keyboard.current != null)
            AddNewInputComponent(typeof(KeyboardInput));
        else
            AddNewInputComponent(typeof(BaseInput));
    }
    /// <summary>
    /// replaces the BaseInput on the player GameObject. As long the type is or is inherreted from BaseInput.
    /// </summary>
    private void AddNewInputComponent(Type inputType)
    {
        if (input != null)
            Destroy(input as UnityEngine.Object);

        input = player.AddComponent(inputType) as IInput;
    }
}