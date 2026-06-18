using UnityEngine;

[CreateAssetMenu(fileName = "CharacterTypeData", menuName = "Character Data/Character Type Data")]
public class CharacterTypeData : ScriptableObject
{
    [SerializeField] private CharacterType characterType;

    [SerializeField] private int baseStrength;
    [SerializeField] private int baseHealth;
    public CharacterType CharacterType => characterType;
    public int BaseStrength => baseStrength;
    public int BaseHealth => baseHealth;
    private void OnValidate()
    {
        if(baseStrength < 1)
            baseStrength = 1;
        if(baseHealth < 1)
            baseHealth = 1;
    }
}