using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Character : MonoBehaviour
{
    [SerializeField] private BaseCharacterClass characterClass;
    [SerializeField] private CharacterTypeData characterTypeData;
    private BaseWeapon weapon;
    private TeamHandler teamHandler;
    private HealthSystem hp;
    private CharacterState characterState = CharacterState.Active;

    public Character Target => target;
    private Character target;
    public ObjectResolver CharacterResolver => characterResolver;
    private ObjectResolver characterResolver = new ObjectResolver();
    
    private List<SpriteRenderer> bodyParts = new List<SpriteRenderer>();

    /// <summary>
    /// Checks if the right component is on the gameObject and add them if not
    /// </summary>
    private void Awake()
    {
        if (GetComponent<Collider2D>() == null)
        {
            Collider2D collider = gameObject.AddComponent<CapsuleCollider2D>();
            collider.isTrigger = true;
            Debug.LogWarning($"No collider on {gameObject.name} adding a basic collider");
        }

        weapon = GetComponent<BaseWeapon>();
        if (weapon == null)
        {
            Debug.LogWarning($"Character: {gameObject.name}, has no weapon, adding a fist");
            weapon = gameObject.AddComponent<Fist>();
        }

        if (GetComponent<HealthSystem>() == null)
        {
            Debug.LogWarning($"Character: {gameObject.name}, has no healthSystem, adding the basic HitPoints system");
            gameObject.AddComponent<HP>();
        }

        if (GetComponent<Rigidbody2D>() == null)
        {
            Rigidbody2D rb = gameObject.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
        }

        teamHandler = GetComponent<TeamHandler>();
        if (teamHandler == null)
        {
            Debug.LogWarning($"Character: {gameObject.name}, has no TeamHandler, adding and asinging a random team");
            teamHandler = gameObject.AddComponent<TeamHandler>();
            teamHandler.DeclareTeam(Random.Range(0, 10), Random.Range(0, 10));
        }
    }

    private void Initionalize(HealthSystem healthSystem)
    {
        if(healthSystem != null)
            healthSystem.Initionalize();
        
        if(weapon != null && characterResolver != null)
            weapon.Initionalize(characterResolver);
    }

    private void Register(HealthSystem healthSystem)
    {
        if (characterResolver == null)
            return;
        characterResolver.Register(characterClass);
        characterResolver.Register(characterTypeData);
        characterResolver.Register(weapon);
        characterResolver.Register(healthSystem);
    }

    private HealthSystem GetHealthSystem() => GetComponent<HealthSystem>();

    private void GetComponents()
    {
        if (characterClass == null)
        {
            characterClass = GetComponent<BaseCharacterClass>();
            if (characterClass == null)
                Debug.LogError($"Character class not assigned for {gameObject.name}");
        }

        if (characterTypeData == null)
            Debug.LogError($"Character type data not assigned for {gameObject.name}");
    }

    private void GetBodyParts()
    {
        Transform body = gameObject.transform.GetChild(0);
        bodyParts.Add(body.GetComponent<SpriteRenderer>());
        for (int childIndex = 0; childIndex < body.childCount; childIndex++)
        {
            GameObject child = body.GetChild(childIndex).gameObject;
            
            for (int grandChildIndex = 0; grandChildIndex < child.transform.childCount; grandChildIndex++)
            {
                GameObject grandChild = child.transform.GetChild(grandChildIndex).gameObject;
                bodyParts.Add(grandChild.GetComponent<SpriteRenderer>());
            }

            bodyParts.Add(child.GetComponent<SpriteRenderer>());
        }
    }

    private void SubscribeToEvents(HealthSystem healthSystem)
    {
        if(healthSystem  != null)
            healthSystem.Death += OnDeath;
    }

    private void PrepareForCombatState()
    {
        SetInActive();
        
        GameResolutionSystem gameResolutionSystem = FindAnyObjectByType<GameResolutionSystem>();
        if(gameResolutionSystem != null)
            gameResolutionSystem.AddTeamLid(gameObject, teamHandler.TeamID == 1);
        
        Combat combatState = FindAnyObjectByType<Combat>();
        if (combatState == null)
            return;
        
        combatState.AddCharacter(this);
        combatState.OnStartTurn += OnStartTurn;
        combatState.OnTick += Tick;
        combatState.OnTurnEnd += SetInActive;
    }

    private void Start()
    {
        GetComponents();
        HealthSystem healthSystem = GetHealthSystem();

        SubscribeToEvents(healthSystem);
        Register(healthSystem);
        Initionalize(healthSystem);
        GetBodyParts();
        PrepareForCombatState();
    }

    public void OnStartTurn()
    {
        characterState = CharacterState.Active;
        foreach (SpriteRenderer bodyPartRender in bodyParts)
            bodyPartRender.color = Color.white;

    }
    private void OnDeath()
    {
        characterState = CharacterState.Dead;
        foreach (SpriteRenderer bodyPartRender in bodyParts)
            bodyPartRender.color = Color.darkRed;
        transform.parent.gameObject.SetActive(false);

        FireControl fireControl = GetComponent<FireControl>();
        Combat combatState = FindAnyObjectByType<Combat>();
        combatState.RemoveCharacter(this);
        combatState.OnStartTurn -= OnStartTurn;
        combatState.OnTick -= Tick;
        combatState.OnTurnEnd -= SetInActive;
        combatState.OnStartTurn -= fireControl.ChooseTarget;
        
        GameResolutionSystem gameResolutionSystem = FindAnyObjectByType<GameResolutionSystem>();
        gameResolutionSystem.RemoveTeamLid(gameObject, teamHandler.TeamID == 1);
    }

    public void SetInActive()
    {
        characterState = CharacterState.Inactive;
        foreach (SpriteRenderer bodyPartRender in bodyParts)
            bodyPartRender.color = Color.darkGray;
        target = null;
    }

    public void Tick()
    {
        if (target == null)
            return;
        // print($"{name} line from {transform.position} to {target.transform.position}");
        // Debug.DrawLine(
        //     transform.position,
        //     target.transform.position,
        //     Color.red,
        //     5f,
        //     false
        // );
        if (characterState != CharacterState.Active)
            return;
        Attack();
        SetInActive();
    }

    private void Attack()
    {
        float trueDamage = CalculateDamage(target.CharacterResolver);
        target.CharacterResolver.Resolve<HealthSystem>()?.TakeDamage(this, trueDamage);
    }

    public float CalculateDamage(ObjectResolver testResolver)
    {
        float damage = weapon.Attack();
        return damage;
    }

    public void SetTarget(Character target)
    {
        if (target == null)
            return;
        if (!target.IsTeamMate(teamHandler.TeamID))
            this.target = target;
    }

    public bool IsTeamMate(int teamId) => teamHandler.TeamID == teamId;

    public bool CanDoAction()
    {
        Debug.LogWarning("Character can't do action");
        //for testing
        return true;
    }
}
