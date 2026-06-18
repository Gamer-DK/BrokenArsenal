using UnityEngine;
public class Combat : GameStateMachine
{
    public delegate void StartTurn();
    public delegate void EndTurn();

    public StartTurn OnStartTurn;
    public EndTurn OnTurnEnd;

}