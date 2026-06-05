using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
public class Cursor : MonoBehaviour
{
    ISelectable selectedAbleObject;
    public delegate void SelectDelegate();
    public event SelectDelegate OnSelect;
    [SerializeField] private float sensitivity = 5f;
    Vector3 MovementDirection = Vector3.zero;
    Vector2 screenBounds;
    SpriteRenderer spriteRenderer;
    Sprite idleCursorSprite;
    Sprite selectedCursorSprite;
    float timer = 0f;
    [SerializeField] private float selectTimer = 0.5f;

    private void Awake()
    {
        screenBounds = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));
        spriteRenderer = GetComponent<SpriteRenderer>();
        idleCursorSprite = Resources.Load<Sprite>("CursorSprite");
        selectedCursorSprite = Resources.Load<Sprite>("SelectCursorSprite");
        spriteRenderer.sprite = idleCursorSprite;
    }
    public void MoveCursor(Vector2 direction)
    {
        MovementDirection.x = direction.x;
        MovementDirection.y = direction.y;
        transform.position += MovementDirection * Time.deltaTime * sensitivity;
        KeepPlayerInsideBounds();
    }
    private void KeepPlayerInsideBounds()
    {
        transform.localPosition = new Vector3(
            Mathf.Clamp(transform.position.x, screenBounds.x * -1, screenBounds.x),
            Mathf.Clamp(transform.position.y, screenBounds.y * -1, screenBounds.y),
            -9);
    }

    public void Select()
    {
        if (timer == 0f)
        {
            spriteRenderer.sprite = selectedCursorSprite;
            timer = selectTimer;
            StartCoroutine(SelectCoroutine());
        }
        timer = selectTimer;
    }

    IEnumerator SelectCoroutine()
    {
        while (timer > 0f)
        {
            timer = Mathf.Clamp(timer - Time.deltaTime, 0f, selectTimer);
            yield return null;
        }

        selectedAbleObject?.Select();
        if (OnSelect == null && selectedAbleObject != null)
            OnSelect += selectedAbleObject.Deselect;
        else if (OnSelect != null)
        {
            OnSelect.Invoke();
            OnSelect = null;
        }

        spriteRenderer.sprite = idleCursorSprite;
    }

    ISelectable selectableTest;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        selectableTest = collision.GetComponent<ISelectable>();
        if (selectableTest != null)
            selectedAbleObject = selectableTest;
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        selectableTest = collision.GetComponent<ISelectable>();
        if (selectableTest != null)
            selectedAbleObject.Hover();
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        selectableTest = collision.GetComponent<ISelectable>();
        if (selectableTest == selectedAbleObject)
            selectedAbleObject = null;
    }
    void OnValidate()
    {
        if (selectTimer < 0.01f)
            selectTimer = 0.01f;
    }
}