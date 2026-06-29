using UnityEngine;

public class TeamHandler : MonoBehaviour
{
    public int TeamID { get; private set; } = 0;
    public int CharacterID { get; private set; } = 0;
    public bool DeclareTeam(int id, int characterID2)
    {
        if (TeamID != 0)
            return false;

        TeamID = id;
        CharacterID = characterID2;

        return true;
    }
}