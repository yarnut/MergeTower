using System.Collections;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class WalkingUnit : Attacker
{
    [SerializeField] private float speed;
    [SerializeField] private Unit destination;
    private IEnumerator moveCoroutine;
    private bool hasDestination = false;

    private void Start()
    {
        checkBehaviour();
    }
    
    private void FindDesination()
    {
        float distance = 100000;
        foreach (Unit unit in GetBattleController().GetUnits())
        {
            if (IsEnemy() != unit.IsEnemy())
            {
                if (Vector2.Distance(transform.position, unit.transform.position) <= distance)
                {
                    distance = Vector2.Distance(transform.position, unit.transform.position);
                    destination = unit;
                    hasDestination = true;
                }
            }
        }
        if (hasDestination)
        {
            destination.onDestroyed += DestinationDestroyed;
            moveCoroutine = MoveToDestination();
            StartCoroutine(moveCoroutine);
        }
    }

    IEnumerator MoveToDestination()
    {
        Vector2 startPos = transform.position;
        Vector2 destinationPos = destination.transform.position;
        float currentTime = 0;
        float totalTime = Vector2.Distance(startPos, destinationPos) / speed;

        while(currentTime < totalTime)
        {
            currentTime += Time.deltaTime;
            Vector2 pos = Vector2.Lerp(startPos, destinationPos, currentTime / totalTime);
            transform.position = pos;
            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, -.5f);
            
            yield return null;
        }
    }

    IEnumerator checkBehaviourCoroutine()
    {
        yield return new WaitForSeconds(.5f);
        checkBehaviour();
    }

    private void DestinationDestroyed()
    {
      //  destination.onDestroyed -= DestinationDestroyed;
        hasDestination = false;
        destination = null;
    }

    private void checkBehaviour()
    {
        Aim();
        if (GetHasTarget() && hasDestination)
        {
            StopCoroutine(moveCoroutine);
            destination = null;
            hasDestination = false;
            Attack();
        }
        else if(!GetHasTarget())
        {
            if (!hasDestination)
            {
                FindDesination();
            }
        }
        StartCoroutine(checkBehaviourCoroutine());
    }
}
