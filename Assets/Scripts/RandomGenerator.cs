using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using Zenject;
using Unity.VisualScripting;
using System;

public class RandomGenerator : MonoBehaviour, IRandomGenerator
{
    private DiContainer _container;
    private IPlayerField field;
    [SerializeField] private GameObject buildingPrefab;
    private List<Cage> cages;
    private List<Cage> emptyCages;
    private Cage cageForBuilding;


 

    [Inject]

    private void Construct(IPlayerField playerField, IBuildingMover buildingMover, DiContainer diContainer)
    {

        field = playerField;
        _container = diContainer;
    }

    public 
    
    void Start()
    {
        cages = field.GetCages();
        StartCoroutine(generateBuilding());

    }

    IEnumerator generateBuilding()
    {
        yield return new WaitForSeconds(2f);
        findEmptyCages();
        findPlace();
    }
  
    private void findEmptyCages()
    {
        emptyCages = new List<Cage>();

        foreach(Cage cage in cages)
        {
            if (cage.IsEmpty)
            {
                emptyCages.Add(cage);
            }
        }

    }
    private void findPlace()
    {
        if(emptyCages.Count > 0)
        {
            int rand = UnityEngine.Random.Range(0, emptyCages.Count);
            cageForBuilding = emptyCages[rand];
            createBuilding();
        }
        else
        {
            print("field is full");
            StartCoroutine(generateBuilding());
        }
       
    }
    public void createBuilding()
    {
        print(_container);
        print(buildingPrefab);
        print(cageForBuilding);

        GameObject building = _container.InstantiatePrefab(buildingPrefab, cageForBuilding.transform.position - new Vector3(0, 0, .1f), Quaternion.identity, null);
        building.transform.SetParent(cageForBuilding.transform.parent, true);
    
        cageForBuilding.SetEmpty(false);
        int rand = UnityEngine.Random.Range(0, 3);
        string type = "ArcherTower";
        switch (rand)
        {
            case 0:
                type = "Tower";
                break;
            case 1:
                type = "Cannon";
                break;
            case 2:
                type = "ArcherTower";
                break;
            default:
                break;

        }

        building.GetComponent<Building>().SetType(type);
        StartCoroutine(generateBuilding());
    }
}
