using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Combat : GameStateMachine
{
    public delegate void TurnEvent();

    public delegate void Tick();

    public event TurnEvent OnStartTurn;
    public event TurnEvent OnTurnEnd;
    public event Tick OnTick;

    Dictionary<Character, ObjectResolver> characters = new Dictionary<Character, ObjectResolver>();

    bool charactersTriedToGetTarget = false;
    bool charactersCanDoAction = true;
    
    private void Start()
    {
        OnTurnEnd?.Invoke();
        OnStartTurn += () => StartCoroutine(TickUpdate());
        OnStartTurn += () => StartCoroutine(SoftLockCheck());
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
    IEnumerator SoftLockCheck()
    {
        do
        {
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
            
            FireControl fireControl = character.Value.Resolve<FireControl>();

            if (fireControl == null)
            {
                Debug.LogWarning($"No FireControl registered for {character.Key.name}");
                continue;
            }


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
            if (!charactersTriedToGetTarget)
                yield return null;
            OnTick?.Invoke();
            yield return null;
        } while (charactersCanDoAction);

    }
}
