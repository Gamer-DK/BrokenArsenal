using UnityEngine;
using System;
public class Character : MonoBehaviour, ITeam, IAmCard
{
    public event Action<GameObject> OnDamageTaken;
    public int TeamID { get; private set; } = 0;
    public int CharacterID { get; private set; } = 0;

    [SerializeField] private BaseCharacterClass characterClass;
    [SerializeField] private CharacterTypeData characterTypeData;
    [SerializeField] private GameObject hand;
    private IAttack weaponComponent;
    protected ObjectResolver characterResolver;

    public float Resistance => characterClass.Resistance;
    public float BaseHealt => characterTypeData.BaseHealth;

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