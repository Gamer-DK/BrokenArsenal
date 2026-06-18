using UnityEngine;
public class SelectFireControlInteract : MonoBehaviour
{
    [SerializeField] private FireControl fireControl;
    GameObject character;
    FireControl currentFireControl;
    public void Initionalize(GameObject character) => this.character = character;

    public void ApplyNewFireControll()
    {
        currentFireControl = character.GetComponent<FireControl>();
        if (currentFireControl != null)
            Destroy(currentFireControl);
        else
            Debug.LogWarning($"No existing FireControl found on {character.name}, adding new one.");
        character.AddComponent(fireControl.GetType());
    }
}