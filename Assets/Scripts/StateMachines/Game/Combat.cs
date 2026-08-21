using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Combat : GameStateMachine
{
    public delegate void StartTurn();
    public delegate void EndTurn();

    public delegate void Tick();

    public event StartTurn OnStartTurn;
    public event EndTurn OnTurnEnd;
    public event Tick OnTick;

    Dictionary<Character, ObjectResolver> characters = new Dictionary<Character, ObjectResolver>();

    bool charactersTriedToGetTarget = false;
    bool charactersCanDoAction = true;
    
    private void Start()
    {
        OnTurnEnd?.Invoke();
        // OnStartTurn += () => SwitchFireControllActiveState(false);
        OnStartTurn += () => StartCoroutine(TickUpdate());
        //OnStartTurn += () => StartCoroutine(SoftLockCheck());
        //OnTurnEnd += ResetCharacterPositions;
        // OnTurnEnd += () => SwitchFireControllActiveState(true);
    }
    public void StartingTurn() => OnStartTurn?.Invoke();
    public void EndingTurn() => OnTurnEnd?.Invoke();

    public void AddCharacter(Character character)
    {
        if (!characters.ContainsKey(character))
            characters.Add(character, character.CharacterResolver);
    }

    public void RemoveCharacter(Character character)
    {
        if (characters.ContainsKey(character))
            characters.Remove(character);
    }
    private void ResetCharacterPositions()
    {
        foreach (KeyValuePair<Character, ObjectResolver> character in characters)
            character.Key.transform.localPosition = Vector3.zero;
    }
    private void SwitchFireControllActiveState(bool activeState)
    {
        throw new NotFiniteNumberException("SwitchFireControllActiveState");
        foreach (KeyValuePair<Character, ObjectResolver> character in characters)
            character.Value.Resolve<FireControlInteract>()?.gameObject.SetActive(activeState);
    }
    IEnumerator SoftLockCheck()
    {
        do
        {
            // print("soft lock check");
            bool charactersAreInSoftLock = true;
            foreach (KeyValuePair<Character, ObjectResolver> character in characters)
                charactersAreInSoftLock = charactersAreInSoftLock && character.Key.CanDoAction();

            if (charactersAreInSoftLock)
                if (!CanResolveSoftLock())
                    charactersCanDoAction = false;
            
            yield return new WaitForSeconds(1);
        } while (charactersCanDoAction);


    }
    private bool CanResolveSoftLock()
    {
        List<KeyValuePair<Character, ObjectResolver>> toChange = new();

        foreach (var character in characters)
        {
            // Debug.Log(
            //     $"{character.Key.name}: " +
            //     $"stored resolver = {character.Value.GetHashCode()}, " +
            //     $"current resolver = {character.Key.CharacterResolver.GetHashCode()}"
            // );
            
            FireControl fireControl = character.Value.Resolve<FireControl>();

            if (fireControl == null)
            {
                Debug.LogError($"No FireControl registered for {character.Key.name}");
                continue;
            }

            // Debug.Log($"{character.Key.name}: {fireControl.GetType().Name}");

            if (fireControl is OpperTunicFireControll)
                toChange.Add(character);
        }

        //For every character that needs to change the fire controll grab the SelectFireControllInteract and apply a new fireControll.
        foreach (var character in toChange)
            character.Key.gameObject.transform.parent.GetComponentInChildren<SelectFireControlInteract>().ApplyNewFireControll<OffenciveFireControll>();
        
        return toChange.Count == 0;
    }
    
    IEnumerator TickUpdate()
    {
        do {
            // print("Tick Update");
            if (!charactersTriedToGetTarget)
                yield return null;
            OnTick?.Invoke();
            yield return null;
        } while (charactersCanDoAction);

    }
}
