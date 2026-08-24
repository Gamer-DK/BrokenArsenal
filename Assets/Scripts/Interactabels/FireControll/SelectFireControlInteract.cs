using System;
using UnityEngine;
public class SelectFireControlInteract : MonoBehaviour
{
    [SerializeField] private FireControl fireControl;
    public FireControl FireControl => fireControl;
    Character character;
    FireControl currentFireControl;
    private Combat combatSystem;

    public void Initionalize(Character character)
    {
        this.character = character;
        combatSystem = FindAnyObjectByType<Combat>();
    }

    public void ApplyFireControll() => ReplaceFireControl(fireControl.GetType());

    public void ApplyNewFireControll<TFireControl>() where TFireControl : FireControl => ReplaceFireControl(typeof(TFireControl));

    private void ReplaceFireControl(Type newFireControl)
    {
        currentFireControl = character.gameObject.GetComponent<FireControl>();
        if (currentFireControl == null)
            Debug.LogWarning($"No existing FireControl found on {character.name}, adding new one.");
        else
        {
            combatSystem.OnStartTurn -= currentFireControl.ChooseTarget;
            character.CharacterResolver.Unregister<FireControl>();
            Destroy(currentFireControl);
        }

        currentFireControl = character.gameObject.AddComponent(newFireControl) as FireControl;


        character.CharacterResolver.Register(currentFireControl);
        if (currentFireControl != null)
            combatSystem.OnStartTurn += currentFireControl.ChooseTarget;
        
    }
}