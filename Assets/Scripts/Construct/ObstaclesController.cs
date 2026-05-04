using UnityEngine;
using System.Collections.Generic;
using Zenject;
using System.Collections;
using UnityEngine;
using System;

public class ObstaclesController : MonoBehaviour, IObstaclesController
{
    [SerializeField] private List<Obstacle> obstacles;
    [SerializeField] private GameObject obstaclePrefab;
    [SerializeField] private IPlayerField field;
    [SerializeField] private float softAmount;
    [SerializeField] private float hardAmount;
    public event Action OnSwitchToConstruct;
    public event Action<float> OnSoftSpent;
    public event Action<float> OnHardSpent;


    [Inject]

    private void Construct(IPlayerField playerField)
    {
        field = playerField;
    }

    private void Start()
    {
        StartCoroutine(delay());
    }

    IEnumerator delay()
    {
        yield return new WaitForSeconds(.01f);
     //   GenerateObstacles();
    }

    private List<int> generateRandomList()
    {
        List<int> list = new List<int>();
        for(int i = 0; i < 50; i++)
        {
            int rand = UnityEngine.Random.Range(0, field.GetCages().Count);
            if (!list.Contains(rand))
            {
                list.Add(rand);
            }
        }
        return list;
    }

    public void SetSoftAmount(float amount)
    {
        softAmount = amount;
    }

    public float GetSoftAmount() => softAmount;

    public void SetHardAmount(float amount)
    {
        hardAmount = amount;
    }

    public float GetHardAmount() => hardAmount;

    /*    private void GenerateObstacles()
        {
            List<int> randomList = generateRandomList();
            for (int i = 0; i < randomList.Count; i++)
            {
                GameObject obstacle = Instantiate(obstaclePrefab, Vector3.zero, Quaternion.identity);
                int cageNum = randomList[i];
                obstacle.transform.SetParent(field.GetCages()[cageNum].transform, true);
                field.GetCages()[cageNum].SetEmpty(false);
                obstacle.GetComponent<Obstacle>().SetType("tree");
                obstacle.GetComponent<Obstacle>().SetController(this);
                obstacle.GetComponent<Obstacle>().SetCage(field.GetCages()[cageNum]);
                obstacle.transform.localScale = obstaclePrefab.transform.localScale;
                obstacles.Add(obstacle.GetComponent<Obstacle>());

            }
            SwitchToConstruct();
        }*/

    public void GenerateObstacles()
    {
        foreach(Cage c in field.GetCages())
        {
            if(c.GetType() == 1 || c.GetType() == 2)
            {
                GameObject obstacle = Instantiate(obstaclePrefab, Vector3.zero, Quaternion.identity);
                obstacle.transform.SetParent(c.transform, true);
                c.SetEmpty(false);
                if(c.GetType() == 1)
                {
                    obstacle.GetComponent<Obstacle>().SetType("tree");
                }
                else
                {
                    obstacle.GetComponent<Obstacle>().SetType("stone");

                }
                obstacle.GetComponent<Obstacle>().SetController(this);
                obstacle.GetComponent<Obstacle>().SetCage(c);
                obstacle.transform.localScale = obstaclePrefab.transform.localScale;
                obstacles.Add(obstacle.GetComponent<Obstacle>());
            }
        }

        SwitchToConstruct();
    }

    public void SwitchToConstruct()
    {
        OnSwitchToConstruct?.Invoke();
        foreach (Obstacle obstacle in obstacles)
        {
            obstacle.SwitchToConstruct();
        }
    }

    public void ProcessTheSale(bool forGold, Obstacle obstacle, float price)
    {
        if (obstacles.Contains(obstacle))
        {
            obstacles.Remove(obstacle);
        }
        obstacle.GetParentCage().SetEmpty(true);
        Destroy(obstacle.gameObject);
        if (forGold)
        {
            OnSoftSpent.Invoke(-price);
        }
        else
        {
            OnHardSpent.Invoke(-price);
        }
        SwitchToConstruct();
    }

    public void SwitchToBattle()
    {
        foreach (Obstacle obstacle in obstacles)
        {
            obstacle.SwitchToBattle();
        }
    }
}
