using UnityEngine;
using System;

[CreateAssetMenu(fileName = "CharacterClassData", menuName = "Character Data/Character Class Data")]
public class BaseCharacterClass : ScriptableObject
{
    [Range(0, 1)][SerializeField] private float resistance;
    [Range(0.1f, 10)][SerializeField] private float strength;
    [Range(0.1f, 2)][SerializeField] private float splashDamageRange;
    public float Resistance => resistance;
    public float Strength => strength;
    public float SplashDamageRange => splashDamageRange;
}