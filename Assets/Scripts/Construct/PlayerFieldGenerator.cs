using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class PlayerFieldGenerator : MonoBehaviour, IPlayerFieldGenerator
{
    [SerializeField] private GameObject cagePrefab;
    [SerializeField] private float distanceMult = .1f;
    private int columns;
    private int rows;
    private float cageDistance;
    private float cageWidth;
    private float cageHeight;
    public event Action OnCagesGenerated;
    [SerializeField] private LevelsSO levelSO;
    private List<Cage> cages;
    [SerializeField] ObstaclesController obstacleController;

    private void Start()
    {
        columns = GetComponent<PlayerField>().GetWidth();
        rows = GetComponent<PlayerField>().GetHeight();
        cageWidth = cagePrefab.GetComponent<SpriteRenderer>().size.x * cagePrefab.transform.localScale.x;
        cageHeight = cagePrefab.GetComponent<SpriteRenderer>().size.y * cagePrefab.transform.localScale.y;
        cageDistance = cageWidth * distanceMult;
        GenerateCages(CalculateStartPoint());
    }

    private Vector3 CalculateStartPoint()
    {
        
        float startX = (cageWidth * columns + cageDistance * (columns - 1)) / -2 + cageWidth / 2;
        float startY = (cageHeight * rows + cageDistance * (rows - 1)) / 2 - cageHeight / 2 + .7f;
        return new Vector3(startX, startY, transform.localPosition.z - .1f);
    }

    private void GenerateCages(Vector3 startPoint)
    {
        cages = new List<Cage>();
        for(int i = 0; i < rows; i++)
        {
            for(int h = 0; h < columns; h++)
            {
                Vector3 pos = new Vector3(startPoint.x + h * (cageWidth + cageDistance), startPoint.y - i * (cageHeight + cageDistance), startPoint.z - i * .01f);
                GameObject cage = Instantiate(cagePrefab, pos, Quaternion.identity);
                cage.transform.SetParent(transform, true);
                cage.GetComponent<Cage>().SetCoordinates(h, i);
                cage.GetComponent<Cage>().SetShine(false);
                cages.Add(cage.GetComponent<Cage>());
            }
        }
        OnCagesGenerated.Invoke();
    }

    public void SetUpMap(int level)
    {
        List<int> cageTypes = levelSO.GetLevel(level - 1);
        for(int i = 0; i < cages.Count; i++)
        {
            Cage c = cages[i];
            if (cageTypes[i] == 4)
            {
                c.gameObject.SetActive(false);
                c.SetEmpty(false);
                c.SetType(4);
            }
            else
            {
                c.SetType(cageTypes[i]);
            }
        }
        obstacleController.GenerateObstacles();
    }
}
