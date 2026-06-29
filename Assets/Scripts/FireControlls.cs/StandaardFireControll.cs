using System;
using System.Collections;
using UnityEngine;
public class StandaardFireControll : FireControl
{
    Collider collider;
    [SerializeField] private float maxVisualDistance;

    public override void Start()
    {
        base.Start();
        collider = gameObject.GetComponent<Collider>();
    }

    //ToDo:Make the character attack and move randomly
    public override void ChooseTarget()
    {
        StopCoroutine(SearchTarget());
        StartCoroutine(SearchTarget());
    }
    public override void ChooseTarget(GameObject attacker)
    {
        throw new System.NotImplementedException();
    }

    public override void CoppyDataFrom(FireControl source)
    {
        throw new System.NotImplementedException();
    }
    IEnumerator SearchTarget()
    {
        if (collider == null)
        {
            Debug.LogWarning($"No collider on:{gameObject.name}");
            yield break;
        }
        while (collider.isTrigger)
        {
            Vector2 origin = transform.position;
            Vector2 direction = transform.right;
            RaycastHit2D[] hits = Physics2D.RaycastAll(origin, direction, maxVisualDistance);
            foreach (RaycastHit2D hit in hits)
            {
                if (hit.collider == null)
                    continue;

                GameObject go = hit.collider.gameObject;
                if (go == gameObject)
                    continue;

                if (TargetIsActive(hit.collider) && TargetIsNotTeamMate(go))
                {
                    target = go;
                    yield return null;
                }
            }
            yield return null;
        }
    }
}