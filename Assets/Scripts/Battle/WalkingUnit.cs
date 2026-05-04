using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using static UnityEngine.GraphicsBuffer;

public class WalkingUnit : Attacker
{
    [SerializeField] private float speed;
    [SerializeField] private Unit destination;
    private IEnumerator moveCoroutine;
    private bool hasDestination = false;
    [SerializeField] private float horisontalMovementCorrection = 0;
    [SerializeField] private float verticalMovementCorrection = 0;
    [SerializeField] private string unitName;
    private ISpawnController _spawnController;
    private Dictionary<string, float> paramsDict;


    [Inject]

    private void Construct(ISpawnController spawnController)
    {
        _spawnController = spawnController;
    }

    private void Start()
    {
        SetParams();
        checkBehaviour();
    }
    
    private void SetParams()
    {
        if (_spawnController.GetParams().ContainsKey(unitName))
        {
            paramsDict = _spawnController.GetParams()[unitName];
            SetDamage(paramsDict["Attack"]);
            SetHealth(paramsDict["HP"]);
        }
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
            checkCorrection();
        }
    }

    private void checkCorrection()
    {
        float mult = 1;
        if (!GetIsMelee())
        {
            mult = 10;
        }
        float randX = UnityEngine.Random.Range(0, GetRange()/mult);
        float randY = UnityEngine.Random.Range(0, GetRange()/mult);
        if(destination.transform.position.x < transform.position.x)
        {
            horisontalMovementCorrection = randX;
        }
        else
        {
            horisontalMovementCorrection = -randX;
        }
        if (destination.transform.position.y < transform.position.y)
        {
            verticalMovementCorrection = randY;
        }
        else
        {
            verticalMovementCorrection = -randY;
        }

    }

    IEnumerator MoveToDestination()
    {
        Vector2 startPos = transform.position;
        Vector2 destinationPos = destination.transform.position + new Vector3(horisontalMovementCorrection, verticalMovementCorrection, 0);
        float currentTime = 0;
        float totalTime = Vector2.Distance(startPos, destinationPos) / speed;

        while(currentTime < 1f)
        {
            currentTime += Time.deltaTime;
            Vector2 pos = Vector2.Lerp(startPos, destinationPos, currentTime / totalTime);
            transform.position = new Vector3 (pos.x, pos.y, transform.position.z);
            yield return null;
        }
        hasDestination = false;
        checkBehaviour();
    }

    IEnumerator checkBehaviourCoroutine()
    {
        yield return new WaitForSeconds(.5f);
        checkBehaviour();
    }

    private void DestinationDestroyed()
    {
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
