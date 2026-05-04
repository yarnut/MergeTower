using UnityEngine;
using System.Collections.Generic;
using Zenject;
using System;

public class BuildingGenerator : MonoBehaviour, IBuildingGenerator
{
    [SerializeField] private List<Transform> spawns;
    [SerializeField] private List<GameObject> buildingPrefabs;
    [SerializeField] private List<GameObject> generatedBuildings;
    private List<Dictionary<string, object>> buildingsConfig;
    private DiContainer _container;
    private IPlayerField _field;
    [SerializeField] private BuildingQueueSO buildingsQueueSO;
    private Dictionary<string, int> buildingsQueue;

    [Inject]

    private void Construct(DiContainer diContainer, IPlayerField field)
    {
        _container = diContainer;
        _field = field;
    }

    public void Start()
    {
        buildingsQueue = buildingsQueueSO.GetParameters();
        GenerateBuildings();
    }

    public List<Transform> GetSpawns() => spawns;

    public void GenerateBuildings()
    {
        DestroyBuildings();
        foreach (Transform spawn in spawns)
        {
            int randNum = UnityEngine.Random.Range(1, 101);
            int topNum = 0;
            int buildIndex = 0;
            foreach(string key in buildingsQueue.Keys)
            {
                topNum += buildingsQueue[key];
                if (randNum <= topNum)
                {
                    break;
                }
                buildIndex++;
            }

            GameObject buildingPrefab = buildingPrefabs[buildIndex];
            GameObject building = _container.InstantiatePrefab(buildingPrefab, Vector3.zero, Quaternion.identity, null);
          //  building.GetComponent<Building>().GetScriptableObject().SetParameters(buildingsConfig, building.GetComponent<Building>().GetID());
            SetBuildingOnSpawn(building, spawn);
        }
    }

    public void SetBuildingOnSpawn(GameObject building, Transform spawn)
    {
        building.transform.SetParent(spawn, true);
        building.transform.localScale = building.transform.localScale * .8f;
        building.GetComponent<BuildingCoordinator>().SetLocalPositionRelativeSprite(new Vector3(0, 0, -1f));
        building.GetComponent<Building>().SetOnBase(true, spawn);
        spawn.GetComponent<Cage>().SetEmpty(false);
        generatedBuildings.Add(building);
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

    public void SetBuildingsConfig(List<Dictionary<string, object>> config)
    {
        buildingsConfig = config;
    }
}
