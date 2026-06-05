using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
public class InputManager : MonoBehaviour
{
    GameObject player;
    BaseInput input;
    public bool IsKeyboardConnected { get; private set; }
    public bool IsControllerConnected { get; private set; }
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
        if(Gamepad.current != null || Gamepad.all.Count > 0)//Forgot how to check if keyboard or gamepad is found
            AddNewInputComponent<ControllerInput>();
        else if(Keyboard.current != null)
            AddNewInputComponent<KeyboardInput>();
        else
            AddNewInputComponent<BaseInput>();
    }
    /// <summary>
    /// replaces the BaseInput on the player GameObject. As long the type is or is inherreted from BaseInput.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    private void AddNewInputComponent<T> () where T:BaseInput 
    {
        Destroy(input);
        input = player.AddComponent<T>();
    }
}