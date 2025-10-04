using UnityEngine;
using System.Collections.Generic;
using Zenject;

public class BuildingGenerator : MonoBehaviour
{
    [SerializeField] private List<Transform> spawns;
    [SerializeField] private List<GameObject> buildingPrefabs;
    [SerializeField] private List<GameObject> generatedBuildings;
    private DiContainer _container;

    [Inject]

    private void Construct(DiContainer diContainer)
    {
        _container = diContainer;
    }

    public void GenerateBuildings()
    {
        DestroyBuildings();
        foreach (Transform spawn in spawns)
        {
            int rand = UnityEngine.Random.Range(0, buildingPrefabs.Count);
            GameObject buildingPrefab = buildingPrefabs[rand];
            GameObject building = _container.InstantiatePrefab(buildingPrefab, Vector3.zero, Quaternion.identity, null);
            building.transform.SetParent(spawn, true);
            building.transform.localScale = building.transform.localScale * .8f;
            building.GetComponent<BuildingCoordinator>().SetLocalPositionRelativeSprite(new Vector3(0, 0, -1f));
            building.GetComponent<Building>().SetOnBase(true);
            generatedBuildings.Add(building);
        }
    }

    private void DestroyBuildings()
    {
        foreach (GameObject building in generatedBuildings)
        {
            if (building)
            {
                if (building.transform.parent.gameObject.tag == "spawn")
                {
                    Destroy(building);
                }
            }  
        }
        generatedBuildings = new List<GameObject>();
    }
}
