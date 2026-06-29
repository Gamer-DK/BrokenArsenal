using System;
using System.Collections.Generic;
using UnityEngine;
public class Combat : GameStateMachine
{
    public delegate void StartTurn();
    public delegate void EndTurn();

    public event StartTurn OnStartTurn;
    public event EndTurn OnTurnEnd;

    Dictionary<GameObject, ObjectResolver> characters = new Dictionary<GameObject, ObjectResolver>();

    private void Start()
    {
        GetCharacters();
        OnStartTurn += CharactersChoseTarget;
        OnStartTurn += () => SwitchFireControllActiveState(false);
        OnStartTurn += CharactersTryDoAction;
        OnTurnEnd += ResetCharacterPositions;
        OnTurnEnd += () => SwitchFireControllActiveState(true);
        //ToDo: activate the characters
    }
    public void StartingTurn() => OnStartTurn?.Invoke();
    public void EndingTurn() => OnTurnEnd?.Invoke();

    private void GetCharacters()
    {
        Character[] characters = FindObjectsByType<Character>();
        foreach (Character character in characters)
            this.characters.Add(character.gameObject, character.CharacterResolver);
    }
    private void CharactersChoseTarget()
    {
        foreach (KeyValuePair<GameObject, ObjectResolver> character in characters)
            character.Value.Resolve<FireControl>()?.ChooseTarget();
    }
    private void ResetCharacterPositions()
    {
        foreach (KeyValuePair<GameObject, ObjectResolver> character in characters)
            character.Key.transform.localPosition = Vector3.zero;
    }
    private void SwitchFireControllActiveState(bool activeState)
    {
        foreach (KeyValuePair<GameObject, ObjectResolver> character in characters)
            character.Value.Resolve<FireControlInteract>()?.gameObject.SetActive(activeState);
    }
    private void CharactersTryDoAction()
    {
        bool charactersAreInSoftLock = true;
        foreach (KeyValuePair<GameObject, ObjectResolver> character in characters)
            charactersAreInSoftLock = charactersAreInSoftLock && (character.Value.Resolve<Character>()?.CanDoAction() ?? true);

        if (charactersAreInSoftLock)
            ResolveSoftLock();
    }
    private void ResolveSoftLock()
    {
        bool canResolveSoftLock = false;
        foreach (KeyValuePair<GameObject, ObjectResolver> character in characters)
        {
            if (character.Value.Resolve<FireControl>() is OpperTunicFireControll)
            {
                AddNewFireControll<OffenciveFireControll>(character);
                canResolveSoftLock = true;
            }
        }
    }

    private void AddNewFireControll<T>(KeyValuePair<GameObject, ObjectResolver> character) where T : FireControl
    {
        character.Value.Unregister<FireControl>();
        Destroy(character.Key.GetComponent<FireControl>());
        FireControl fireControl = character.Key.AddComponent<T>();
        fireControl.ChooseTarget();
        
    }
}