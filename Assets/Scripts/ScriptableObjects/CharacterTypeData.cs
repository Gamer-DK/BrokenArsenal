using UnityEngine;

[CreateAssetMenu(fileName = "CharacterTypeData", menuName = "Character Data/Character Type Data")]
public class CharacterTypeData : ScriptableObject
{
    public CharacterType characterType;

    public int baseStrength;
    public int baseHealth;
}