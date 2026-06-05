using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BaseInput : MonoBehaviour
{
    protected KeyCode selectKey = KeyCode.Return;
    protected Vector2 rawAxesInputValue;

    public virtual void Initialize(ObjectResolver resolver/*, List<RawAxesInput> rawAxesInputFunctions, List<SelectInput> selectInputFunctions*/)
    {
        rawAxesInputValue = Vector2.zero;
    }
    public virtual Vector2 GetRawAxes()
    {
        rawAxesInputValue.x = Input.GetAxisRaw("Horizontal");
        rawAxesInputValue.y = Input.GetAxisRaw("Vertical");
        rawAxesInputValue = rawAxesInputValue.normalized;
        return rawAxesInputValue;
    }
    public virtual bool IsSelectKeyDown() => Input.GetKey(selectKey);
}