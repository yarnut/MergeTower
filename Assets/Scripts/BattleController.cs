using UnityEngine;
using System.Collections.Generic;
using System;

public class BattleController : MonoBehaviour, IBattleController
{
    [SerializeField] private List<Unit> units;
    [SerializeField] private List<Spawn> spawns;
    [SerializeField] private int totalEnemiesToSpawn = 10;
    public event Action onBattleEnd;

    public List<Unit> GetUnits() => units;

    public void ResetController()
    {
        foreach (Unit u in units)
        {
            if (u.IsEnemy())
            {
                Destroy(u.gameObject);
            }
        }
        units = new List<Unit>();
        totalEnemiesToSpawn = 10;
    }

    public void GenerateUnits()
    {
        foreach(Spawn s in spawns)
        {
            s.GenerateUnit();
        }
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
        if((enemies == 0 && totalEnemiesToSpawn == 0) || friends == 0)
        {
            onBattleEnd.Invoke();
            ResetController();
        }
    }

    public void TotalEnemiesDecrease()
    {
        totalEnemiesToSpawn--;
    }

    public int GetTotalEnemies() => totalEnemiesToSpawn;
}
