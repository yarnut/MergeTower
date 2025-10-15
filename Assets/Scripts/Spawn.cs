using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Zenject;

public class Spawn : MonoBehaviour
{
    [SerializeField] private List<GameObject> unitPrefabs;
    private float delay = 5f;
    private IPlayerField _field;
    private IBattleController _battleController;
    private DiContainer _container;

    [Inject]

    private void Construct(IPlayerField playerField, IBattleController battleController, DiContainer container)
    {
        _field = playerField;
        _battleController = battleController;
        _container = container;
    }

    public void GenerateUnit()
    {
        if(_battleController.GetTotalEnemies() > 0)
        {
            int rand = UnityEngine.Random.Range(0, unitPrefabs.Count);
            GameObject unit = _container.InstantiatePrefab(unitPrefabs[rand], Vector3.zero, Quaternion.identity, transform.parent);
            unit.transform.position = transform.position;
            unit.transform.SetParent(_field.GetTransform(), true);
            unit.transform.localPosition = unit.transform.localPosition - new Vector3(0, 0, .5f);
            unit.transform.localScale = unitPrefabs[rand].transform.localScale;
            _battleController.GetUnits().Add(unit.GetComponent<Unit>());
            unit.GetComponent<Unit>().onDestroyed += _battleController.CheckBattleEnd;
            if (unit.GetComponent<Unit>().IsEnemy())
            {
                _battleController.TotalEnemiesDecrease();
            }
            StartCoroutine(Generate());
        }
    }

    IEnumerator Generate()
    {
        yield return new WaitForSeconds(delay);
        GenerateUnit();
    }
}
