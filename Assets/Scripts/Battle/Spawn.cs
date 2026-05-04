using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Zenject;

public class Spawn : MonoBehaviour
{
    [SerializeField] private List<GameObject> unitPrefabs;
    private float delay = 5f;
    private IBattleController _battleController;
    private DiContainer _container;
    private IEnumerator genCoroutine;
    [SerializeField] private GameObject yetiPrefab;
    [SerializeField] private GameObject yetiDogPrefab;
    [SerializeField] private GameObject yetiArcherPrefab;
    private GameObject currentPrefab;

    [Inject]

    private void Construct(IBattleController battleController, DiContainer container)
    {
        _battleController = battleController;
        _container = container;
    }

    private void Awake()
    {
        genCoroutine = Generate();
    }

    public void GenerateUnit()
    {
        if(_battleController.GetTotalEnemies() > 0 || !unitPrefabs[0].GetComponent<Unit>().IsEnemy())
        {
            int rand = UnityEngine.Random.Range(0, unitPrefabs.Count);
            GameObject unit = _container.InstantiatePrefab(unitPrefabs[rand], Vector3.zero, Quaternion.identity, transform.parent);
            unit.transform.position = transform.position;
            unit.transform.SetParent(_battleController.GetFieldTransform(), true);
            unit.transform.localPosition = unit.transform.localPosition - new Vector3(0, 0, .5f);
            if (!unit.GetComponent<Unit>().IsEnemy())
            {
                unit.transform.localPosition = unit.transform.localPosition - new Vector3(0, 0, .5f);
            }
            unit.transform.localScale = unitPrefabs[rand].transform.localScale;
            _battleController.GetUnits().Add(unit.GetComponent<Unit>());
            unit.GetComponent<Unit>().onDestroyed += _battleController.CheckBattleEnd;
            if (unit.GetComponent<Unit>().IsEnemy())
            {
                _battleController.TotalEnemiesDecrease();
            }
            genCoroutine = Generate();
            StartCoroutine(genCoroutine);
        }
    }

    public void GenerateUnitFromQueue(string name)
    {
        switch (name)
        {
            case "Yeti": currentPrefab = yetiPrefab; break;
            case "Yeti Archer": currentPrefab = yetiArcherPrefab; break;
            case "Yeti Dog": currentPrefab = yetiDogPrefab; break;
            default: currentPrefab = yetiPrefab; break;
        }
        GameObject unit = _container.InstantiatePrefab(currentPrefab, Vector3.zero, Quaternion.identity, transform.parent);
        unit.transform.position = transform.position;
        unit.transform.SetParent(_battleController.GetFieldTransform(), true);
        unit.transform.localPosition = unit.transform.localPosition - new Vector3(0, 0, .5f);
        if (!unit.GetComponent<Unit>().IsEnemy())
        {
            unit.transform.localPosition = unit.transform.localPosition - new Vector3(0, 0, .5f);
        }
        unit.transform.localScale = currentPrefab.transform.localScale;
        _battleController.GetUnits().Add(unit.GetComponent<Unit>());
        unit.GetComponent<Unit>().onDestroyed += _battleController.CheckBattleEnd;
        if (unit.GetComponent<Unit>().IsEnemy())
        {
            _battleController.TotalEnemiesDecrease();
        }
    }

    public void DelayedUnitGenerate(string name)
    {
        StartCoroutine(DelayBeforGenerating(name));
    }

    IEnumerator DelayBeforGenerating(string name)
    {
        yield return new WaitForSeconds(.5f);
        GenerateUnitFromQueue(name);
    }

    public void StopGenerating()
    {
        StopCoroutine(genCoroutine);
    }

    IEnumerator Generate()
    {
        yield return new WaitForSeconds(delay);
        GenerateUnit();
    }


}
