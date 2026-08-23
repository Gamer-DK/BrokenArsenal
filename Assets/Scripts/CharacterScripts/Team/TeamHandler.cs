using UnityEngine;

public class TeamHandler : MonoBehaviour
{
    [SerializeField]private TeamID teamID = 0;
    [SerializeField]private int characterID = 0;
    public TeamID TeamID => teamID;
    public int CharacterID => characterID;
    public bool DeclareTeam(TeamID id, int characterID2)
    {
        if (TeamID != 0)
            return false;

        teamID = id;
        characterID = characterID2;

        return true;
    }
}