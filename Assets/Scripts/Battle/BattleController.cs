using UnityEngine;
using System.Collections.Generic;
using System;


public class BattleController : MonoBehaviour, IBattleController
{
    [SerializeField] private List<Unit> units;
    [SerializeField] private List<Spawn> spawns;
    [SerializeField] private int totalEnemiesToSpawn = 10;
    [SerializeField] private Transform _fieldTransform;
    public event Action<bool> onBattleEnd;
    public event Action onBattleStart;
    [SerializeField] EnemieSpawner spawner;
    [SerializeField] private int wave = 0;
    [SerializeField] private int level = 0;

    public void SetLevel(int curLevel)
    {
        level = curLevel;
    }

    public void SetWave(int curWave)
    {
        wave = curWave;
    }

    public List<Unit> GetUnits() => units;

    public List<Spawn> GetSpawns() => spawns;

    private void Start()
    {
        wave = 0;
    }

    public void ResetController()
    {
        foreach (Unit u in units)
        {
            if (u.IsWalking())
            {
                Destroy(u.gameObject);
            }
        }
        
        units = new List<Unit>();
        CheckSpawns();
        foreach(Spawn spawn in spawns)
        {
            spawn.StopGenerating();
        }
        totalEnemiesToSpawn = 10;
        onBattleStart?.Invoke();
    }

    private void CheckSpawns()
    {
        for(int i = spawns.Count - 1; i >= 0; i--)
        {
            spawns.RemoveAt(i);
        }
    }

    public void GenerateUnits()
    {
        foreach(Spawn s in spawns)
        {
            s.GenerateUnit();
        }
        spawner.GetQueue(level, wave);
    }

    public void CheckBattleEnd()
    {
        print("checkBattleEnd");
        int enemies = 0;
        int friends = 0;
        foreach(Unit u in units)
        {
            if (u.IsEnemy())
            {
                enemies++;
            }
            else
            {
                friends++;
            }
        }
        if((enemies == 0 && spawner.IsUnitQueueEmpty()) || friends == 0)
        {
            if(friends == 0)
            {
                onBattleEnd.Invoke(true);
            }
            else
            {
                wave++;
                onBattleEnd.Invoke(false);
            }
            ResetController();

        }
    }

    public void TotalEnemiesDecrease()
    {
        totalEnemiesToSpawn--;
    }

    public int GetTotalEnemies() => totalEnemiesToSpawn;

    public void SetFieldTransform(Transform transform)
    {
        _fieldTransform = transform;
    }

    public Transform GetFieldTransform() => _fieldTransform;
}
