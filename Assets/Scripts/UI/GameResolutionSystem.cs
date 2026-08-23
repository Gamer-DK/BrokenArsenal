using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;


public class GameResolutionSystem:MonoBehaviour
{
    [SerializeField] private UnityEvent OnPlayerWin;
    [SerializeField] private UnityEvent OnEnemyWin;
    private TMP_Text progresionText;
    Slider progresionSlider;
    private List<GameObject> playerTeam = new List<GameObject>();
    private List<GameObject> enemyTeam = new List<GameObject>();
    
    
    private void Awake()
    {
        progresionSlider = GetComponentInChildren<Slider>();
        progresionText = GetComponentInChildren<TMP_Text>();
    }

    private void UpdateProgresionSlider()
    {
        if (progresionSlider == null)
        {
            progresionSlider = GetComponent<Slider>();
            if (progresionSlider == null)
                return;
        }

        int totalTeamCount = playerTeam.Count + enemyTeam.Count;
        float playerTeamWeightPercentage = totalTeamCount == 0 ? 0f : (float)playerTeam.Count / totalTeamCount;
        // float playerTeamWeightPercentage = playerTeam.Count / (playerTeam.Count + enemyTeam.Count);
        progresionSlider.value = playerTeamWeightPercentage;
    }

    private void UpdateProgresionText() => progresionText.text = $"{playerTeam.Count} v/s {enemyTeam.Count}";

    private void WinCheck()
    {
        if(playerTeam.Count <= 0)
            OnEnemyWin?.Invoke();
        else if (enemyTeam.Count <= 0)
            OnPlayerWin?.Invoke();
    }
    public void AddTeamLid(GameObject lid, bool isPlayerTeam)
    {
        if (isPlayerTeam)
            playerTeam.Add(lid);
        else
            enemyTeam.Add(lid);
        UpdateProgresionSlider();
        UpdateProgresionText();
    }

    public void RemoveTeamLid(GameObject lid, bool isPlayerTeam)
    {
        if (isPlayerTeam)
        {
            if (playerTeam.Contains(lid))
                playerTeam.Remove(lid);
        }
        else
        {
            if(enemyTeam.Contains(lid))
                enemyTeam.Remove(lid);
        }
        UpdateProgresionSlider();
        UpdateProgresionText();
        WinCheck();
    }
    
    
}
