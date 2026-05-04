using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class EnemieSpawner : MonoBehaviour
{
    [SerializeField] private EnemiesQueueSO enemieQSO;
    private Dictionary<string, int> enemiesQ;
    [SerializeField] public List<string> enemiesForBorn;
    [SerializeField] List<Spawn> spawns;
    [SerializeField] int unitNumber = 0;
    private bool unitQueueEmpty = false;
    [SerializeField] int curLevel;
    [SerializeField] int curWave;


    public bool IsUnitQueueEmpty() => unitQueueEmpty;

    public void GetQueue(int level, int wave)
    {
        curLevel = level - 1;
        curWave = wave;
        unitNumber = 0;
        enemiesQ = enemieQSO.GetWave(curLevel, wave);
        enemiesForBorn = new List<string>();

        int c = enemiesQ["Yeti Dog"];
        for (int i = 0; i < c; i++)
        {
            enemiesForBorn.Add("Yeti Dog");
        }
        c = enemiesQ["Yeti"];
        for (int i = 0; i < c; i++)
        {
            enemiesForBorn.Add("Yeti");
        }
        c = enemiesQ["Yeti Archer"];
        for (int i = 0; i < c; i++)
        {
            enemiesForBorn.Add("Yeti Archer");
        }
        unitQueueEmpty = false;
        GenerateGroup();
    }

    public void GenerateGroup()
    {
        if(enemiesForBorn.Count <= unitNumber)
        {
            unitQueueEmpty = true;
            return;
        }
        else if(enemiesForBorn.Count - unitNumber <= spawns.Count)
        {
            int i = 0;
            for(int z = unitNumber; z < enemiesForBorn.Count; z++)
            {
                if (enemiesForBorn[z].Contains("Archer"))
                {
                    spawns[i].DelayedUnitGenerate(enemiesForBorn[z]);
                }
                else
                {
                    spawns[i].GenerateUnitFromQueue(enemiesForBorn[z]);
                }
                unitNumber++;
                i++;
            }
        }
        else
        {
            foreach(Spawn spawn in spawns)
            {
                if (enemiesForBorn[unitNumber].Contains("Archer"))
                {
                    spawn.DelayedUnitGenerate(enemiesForBorn[unitNumber]);
                }
                else
                {
                    spawn.GenerateUnitFromQueue(enemiesForBorn[unitNumber]);
                }
                unitNumber++;
            }
        }
        StartCoroutine(delayBetweenNextGroup());
    }

    IEnumerator delayBetweenNextGroup()
    {
        yield return new WaitForSeconds(5f);
        GenerateGroup();
    }
}
