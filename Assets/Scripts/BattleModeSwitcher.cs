using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class BattleModeSwitcher : MonoBehaviour
{
    [SerializeField] private Transform _map;
    [SerializeField] private Text timerText;
    private int seconds = 0;
    private IBuildingMover _buildingMover;
    private List<GameObject> duplicatedBuildings;
    private DiContainer _container;
    private IBattleController _battleController;

    [Inject]

    private void Construct(DiContainer diContainer, IBuildingMover mover, IBattleController battleController)
    {
        _buildingMover = mover;
        _container = diContainer;
        _battleController = battleController;
    }

    public void SwitchToBattleMode()
    {
        StartCoroutine(MoveMap(true));
        seconds = 180;
        timerText.text = seconds.ToString();
        DuplicateBuildings();
     //   StartCoroutine(Delay());
        _battleController.onBattleEnd += SwitchToConstruct; 
    }

    private void DuplicateBuildings()
    {
        duplicatedBuildings = new List<GameObject>();
        foreach(Building b in _buildingMover.GetBuildings())
        {
            if (b.transform.parent.gameObject.tag != "spawn")
            {
                GameObject duplicatedBuilding = _container.InstantiatePrefab(b.gameObject, b.transform.position, Quaternion.identity, b.transform.parent);
                duplicatedBuilding.transform.SetParent(b.transform.parent, true);
                duplicatedBuilding.transform.localPosition = b.transform.localPosition;
                duplicatedBuilding.transform.localScale = b.transform.localScale;
                Destroy(duplicatedBuilding.GetComponent<Building>());
                try
                {
                    duplicatedBuilding.GetComponent<Attacker>().enabled = true;
                }
                catch
                {
                    duplicatedBuilding.GetComponent<Unit>().enabled = true;
                }
                duplicatedBuildings.Add(duplicatedBuilding);
                _battleController.GetUnits().Add(duplicatedBuilding.GetComponent<Unit>());
                duplicatedBuilding.GetComponent<Unit>().onDestroyed += _battleController.CheckBattleEnd;
            }
            b.gameObject.SetActive(false);
        }
    }

    private void ReleaseDuplicatedBuildings()
    {
        foreach(GameObject b in duplicatedBuildings)
        {
            Destroy(b);
        }
        duplicatedBuildings = new List<GameObject>();
        foreach (Building b in _buildingMover.GetBuildings())
        {
            b.gameObject.SetActive(true);
        }
    }

    IEnumerator MoveMap(bool toBattle)
    {
        float movementTime = 0.5f;
        float currentTime = 0;
        Vector3 currentPos = _map.localPosition;
        Vector3 targetPos = new Vector3(0, 0, .05f);
        if (toBattle)
        {
            targetPos = new Vector3(0, -2.5f, 0.05f);
        }
        while(currentTime < movementTime)
        {
            currentTime += Time.deltaTime;
            _map.localPosition = Vector3.Lerp(currentPos, targetPos, currentTime / movementTime);
            yield return null;
        }
        if (toBattle)
        {
            _battleController.GenerateUnits();
        }
    }

    IEnumerator Delay()
    {
        yield return new WaitForSeconds(1f);
        seconds--;
        timerText.text = seconds.ToString();
        if(seconds <= 0)
        {
            SwitchToConstruct();
        }
        else
        {
            StartCoroutine(Delay());
        }
    }

    private void SwitchToConstruct()
    {
        ReleaseDuplicatedBuildings();
        StartCoroutine(MoveMap(false));
    }
}
