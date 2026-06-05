using UnityEngine;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
public class Character : MonoBehaviour, ITakeDamage, ITeam
{
    public event Action<GameObject> OnDamageTaken;
    public int TeamID { get; private set; } = 0;
    public int CharacterID { get; private set; } = 0;
    public float Health { get; protected set; } = 10;

    [SerializeField] private BaseCharacterClass characterClass;
    [SerializeField] private CharacterTypeData characterTypeData;
    private IAttack weaponComponent;
    protected ObjectResolver characterResolver;

    protected virtual void Awake()
    {
        characterResolver = new ObjectResolver();
        if(characterClass == null)
        {
            Debug.LogError($"Character class not assigned for {gameObject.name}");
            return;
        }
        if(characterTypeData == null)
        {
            Debug.LogError($"Character type data not assigned for {gameObject.name}");
            return;
        }
        characterResolver.Register(characterClass);
        characterResolver.Register(characterTypeData);
        weaponComponent = GetComponent<IAttack>();
        if (weaponComponent != null)
            characterResolver.Register(weaponComponent);
    }
    public async Task TakeDamage(float damage, GameObject source)
    {
        Health -= damage * characterClass.Resistance;
        OnDamageTaken?.Invoke(source);
        if (Health <= 0)
        {
            // Handle character death logic here
            Debug.Log($"{gameObject.name} has been defeated by {source.name}!");
        }
    }
    public bool DeclareTeam(int id, int characterID2)
    {
        if (TeamID != 0)
            return false;

        TeamID = id;
        CharacterID = characterID2;

        return true;
    }

    //ToDo: Add FireControls
    //ToDo: Add MovementLogic
    //ToDo: Add fightLogic
}