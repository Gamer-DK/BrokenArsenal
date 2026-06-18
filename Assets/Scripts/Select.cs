using UnityEngine;
using UnityEngine.Events;
public class SelectableObject : MonoBehaviour
{

    public UnityEvent OnSelect;
    public UnityEvent OnDeselect;
    public UnityEvent OnHover;
    public UnityEvent OnGrab;
    public UnityEvent OnRelease;

    public void Select() => OnSelect?.Invoke();
    public void Deselect() => OnDeselect?.Invoke();
    public void Hover() => OnHover?.Invoke();

    public void Grab() => OnGrab?.Invoke();

    public void Release() => OnRelease?.Invoke();
}