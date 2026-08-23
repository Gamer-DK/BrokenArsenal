using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BaseInput : MonoBehaviour, IInput
{
    protected KeyCode selectKey = KeyCode.Return;
    protected Vector2 rawAxesInputValue = Vector2.zero;
    
    public virtual Vector2 GetRawAxes()
    {
        rawAxesInputValue.x = Input.GetAxisRaw("Horizontal");
        rawAxesInputValue.y = Input.GetAxisRaw("Vertical");
        rawAxesInputValue = rawAxesInputValue.normalized;
        return rawAxesInputValue;
    }
    public virtual bool IsSelectKeyDown() => Input.GetKey(selectKey);
}