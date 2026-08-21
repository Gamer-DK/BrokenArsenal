using System;
using System.Collections;
using UnityEngine;

public class StandardFireControll : FireControl
{
    Collider2D collider;

    public override void Start()
    {
        base.Start();
        collider = gameObject.GetComponent<Collider2D>();
    }

    public override void ChooseTarget()
    {
        StopCoroutine(SearchTarget());
        StartCoroutine(SearchTarget());
    }

    public override void CoppyDataFrom(FireControl source)
    {
        StandardFireControll sourceData = (StandardFireControll)source;

        maxViewDistance = sourceData.maxViewDistance;
    }

    IEnumerator SearchTarget()
    {
        print("ChooseTarget StandardFireControll");

        if (collider == null)
        {
            Debug.LogError($"No collider on:{gameObject.name}");
            yield break;
        }

        do
        {
            Vector2 origin = transform.position;
            Vector2 direction = transform.right * -1;
            RaycastHit2D[] hits = Physics2D.RaycastAll(origin, direction, maxViewDistance);
            foreach (RaycastHit2D hit in hits)
            {
                if (hit.collider == null)
                    continue;

                GameObject go = hit.collider.gameObject;
                if (go == gameObject)
                    continue;

                Character target = go.GetComponent<Character>();
                bool isVallidTarget = TargetIsActive(hit.collider) && TargetIsNotTeamMate(target);
                print($"StandardFireControll isVallidTarget: {isVallidTarget}");
                if (isVallidTarget)
                {
                    this.target = target;
                    InvokeChosenTarget();
                    break;
                }
            }

            yield return null;
        } while (collider.isTrigger);
    }
}
