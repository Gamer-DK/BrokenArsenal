using UnityEngine;
using System;

public abstract class BaseCharacterClass : MonoBehaviour
{
    [SerializeField] protected float lightArmorDamageAmplifier;
    [SerializeField] protected float heavyArmorDamageAmplifier;
    [SerializeField] protected float mediumArmorDamageAmplifier;

    [SerializeField] protected float fiewDistance = 10;

    public float FiewDistance => fiewDistance;

    private Character target;

    public abstract float Attack(BaseCharacterClass target);
}