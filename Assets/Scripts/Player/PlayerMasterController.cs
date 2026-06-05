using System.Collections.Generic;
using UnityEngine;
public class PlayerMasterController : MonoBehaviour
{
    Cursor cursor;
    ObjectResolver playerResolver;
    InputManager inputSystem;
    List<InputManager.RawAxesInput> rawAxesInputFunctions = new();
    List<InputManager.SelectInput> selectInputFunctions = new();
    private void Start()
    {
        cursor = FindAnyObjectByType<Cursor>();
        if (cursor == null)
            cursor = MakeCursor();
        rawAxesInputFunctions.Add(cursor.MoveCursor);
        selectInputFunctions.Add(cursor.Select);
        playerResolver = new ObjectResolver();
        playerResolver.Register(this);
        GetInputManager(GetComponent<InputManager>());
    }
    private void GetInputManager(InputManager inputManager)
    {
        inputSystem = inputManager;
        if (inputManager == null)
        {
            Debug.LogWarning("There is no InputManager. The player will not receive input.");
            return;
        }
        inputManager.Initionalize(playerResolver);
        inputManager.OnRawAxesInput += cursor.MoveCursor;
        inputManager.OnSelectInput += cursor.Select;
    }
    private Cursor MakeCursor()
    {
        Debug.Log("No Cursor found in scene. Creating new Cursor.");
        GameObject cursorObj = new GameObject("Cursor");
        cursorObj.AddComponent<SpriteRenderer>();
        cursorObj.AddComponent<Cursor>();

        CircleCollider2D cursorCollider = cursorObj.AddComponent<CircleCollider2D>();
        cursorCollider.isTrigger = true;
        cursorCollider.radius = 0.25f;

        Rigidbody2D rigidbody = cursorObj.AddComponent<Rigidbody2D>();
        rigidbody.gravityScale = 0;
        rigidbody.constraints = RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezePositionY;

        return cursorObj.GetComponent<Cursor>();
    }

}