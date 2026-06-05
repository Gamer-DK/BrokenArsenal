using UnityEngine;

public interface ITeam
{
    int TeamID { get; }
    int CharacterID { get; }
    bool DeclareTeam(int id, int characterID2);
}