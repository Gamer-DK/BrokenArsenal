using UnityEngine;

public interface IInput
{
    public Vector2 GetRawAxes();
    public bool IsSelectKeyDown();
}