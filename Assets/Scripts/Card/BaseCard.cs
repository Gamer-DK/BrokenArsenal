using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class BaseCard : MonoBehaviour
{
    [SerializeField] List<GameObject> OtherCardParts;
    float delay = 0;
    public void Show()
    {
        SwitchActiveState(true);
        delay = 1f;
        StartCoroutine(AutoDisable());
    }
    IEnumerator AutoDisable()
    {
        while (delay > 0)
        {
            delay -= Time.deltaTime;
            yield return null;
        }
        SwitchActiveState(false);
    }
    void SwitchActiveState(bool activeState)
    {
        foreach (GameObject part in OtherCardParts)
            part.SetActive(!activeState);
        gameObject.SetActive(activeState);
    }
}