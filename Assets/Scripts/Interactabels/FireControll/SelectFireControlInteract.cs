using UnityEngine;
public class SelectFireControlInteract : MonoBehaviour
{
    [SerializeField] private FireControl fireControl;
    public FireControl FireControl => fireControl;
    Character character;
    FireControl currentFireControl;
    public void Initionalize(Character character) => this.character = character;

    public void ApplyNewFireControll()
    {
        currentFireControl = character.gameObject.GetComponent<FireControl>();

        if (currentFireControl == null)
            Debug.LogWarning($"No existing FireControl found on {character.name}, adding new one.");
        else
        {
            character.CharacterResolver.Unregister<FireControl>();
            Destroy(currentFireControl);
        }
        currentFireControl = character.gameObject.AddComponent(fireControl.GetType()) as FireControl;

        character.CharacterResolver.Register(currentFireControl);

        // Debug.Log(
        //     $"Added FireControl: {fireControl.GetType()}, "+
        //     $"Registered FireControl: {currentFireControl}, " +
        //     $"resolver result: {character.CharacterResolver.Resolve<FireControl>()}"
        // );
    }
}