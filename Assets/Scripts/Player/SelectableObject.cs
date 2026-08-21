using UnityEngine;
using UnityEngine.Events;
public class SelectableObject : MonoBehaviour
{
    [SerializeField] private UnityEvent onSelect;
    [SerializeField] private UnityEvent onDeselect;
    [SerializeField] private UnityEvent onHover;
    [SerializeField] private UnityEvent onGrab;
    [SerializeField] private UnityEvent onRelease;

    public void Select() => onSelect?.Invoke();
    public void Deselect() => onDeselect?.Invoke();
    public void Hover() => onHover?.Invoke();

    public void Grab() => onGrab?.Invoke();

    public void Release() => onRelease?.Invoke();
}
