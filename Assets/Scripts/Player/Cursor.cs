using System.Collections;
using UnityEngine;
public class Cursor : MonoBehaviour
{
    SelectableObject selectedAbleObject;
    public delegate void GrabDelegate();
    public delegate void SelectDelegate();
    public delegate void CancelGrabDelegate();
    public event SelectDelegate OnSelect;
    public event GrabDelegate OnGrab;
    public event CancelGrabDelegate OnRelease;
    [SerializeField] private float sensitivity = 5f;
    Vector3 movementDirection = Vector3.zero;
    Vector2 screenBounds;
    SpriteRenderer spriteRenderer;
    Sprite idleCursorSprite;
    Sprite selectedCursorSprite;
    float timer = 0f;
    [SerializeField] private float selectTimer = 0.5f;
    [SerializeField] private int spriteLayer = 10;

    private void Awake()
    {
        screenBounds = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));
        spriteRenderer = GetComponent<SpriteRenderer>();
        idleCursorSprite = Resources.Load<Sprite>("Sprites/CursorSprite");
        selectedCursorSprite = Resources.Load<Sprite>("Sprites/SelectCursorSprite");
        spriteRenderer.sprite = idleCursorSprite;
        spriteRenderer.sortingOrder = spriteLayer;
    }
    public void MoveCursor(Vector2 direction)
    {
        movementDirection.x = direction.x;
        movementDirection.y = direction.y;
        transform.position += movementDirection * Time.deltaTime * sensitivity;
        KeepPlayerInsideBounds();
    }
    private void KeepPlayerInsideBounds()
    {
        transform.localPosition = new Vector2(
            Mathf.Clamp(transform.position.x, screenBounds.x * -1, screenBounds.x),
            Mathf.Clamp(transform.position.y, screenBounds.y * -1, screenBounds.y)
            );
    }

    public void Grab()
    {
        if (timer == 0f)
        {
            selectedAbleObject?.Select();
            selectedAbleObject?.Grab();
            if (selectedAbleObject != null)
                OnRelease += selectedAbleObject.Release;
            spriteRenderer.sprite = selectedCursorSprite;
            timer = selectTimer;
            StartCoroutine(GrabCoroutine());
        }
        timer = selectTimer;
    }

    IEnumerator GrabCoroutine()
    {
        while (timer > 0f)
        {
            timer = Mathf.Clamp(timer - Time.deltaTime, 0f, selectTimer);
            yield return null;
        }
        OnRelease?.Invoke();
        OnRelease = null;
        if (OnSelect == null && selectedAbleObject != null)
            OnSelect += selectedAbleObject.Deselect;
        else if (OnSelect != null)
        {
            OnSelect.Invoke();
            OnSelect = null;
        }

        spriteRenderer.sprite = idleCursorSprite;
    }

    SelectableObject selectableTest;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        selectableTest = collision.GetComponent<SelectableObject>();
        if (selectableTest != null)
            selectedAbleObject = selectableTest;
    }
    private void OnTriggerStay2D(Collider2D collision) => collision.GetComponent<SelectableObject>()?.Hover();
    private void OnTriggerExit2D(Collider2D collision)
    {
        selectableTest = collision.GetComponent<SelectableObject>();
        if (selectableTest == selectedAbleObject)
            selectedAbleObject = null;
    }
    void OnValidate()
    {
        if (selectTimer < 0.01f)
            selectTimer = 0.01f;
    }
}
