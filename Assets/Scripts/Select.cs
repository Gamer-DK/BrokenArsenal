using UnityEngine;
using UnityEngine.Events;
public class SelectableObject : MonoBehaviour, ISelectable
{

    public UnityEvent OnSelect;
    public UnityEvent OnDeselect;
    public UnityEvent OnHover;

    public void Select() => OnSelect?.Invoke();
    public void Deselect() => OnDeselect?.Invoke();
    public void Hover() => OnHover?.Invoke();
}