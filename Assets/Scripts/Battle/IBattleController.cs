using UnityEngine;
using System.Collections.Generic;
using System;

public interface IBattleController
{
    public List<Unit> GetUnits();
    public void GenerateUnits();

    public event Action<bool> onBattleEnd;

    public event Action onBattleStart;

    public void ResetController();

    public void TotalEnemiesDecrease();

    public int GetTotalEnemies();

    public void CheckBattleEnd();

    public List<Spawn> GetSpawns();

    public void SetFieldTransform(Transform transform);

    public Transform GetFieldTransform();

    public void SetLevel(int curLevel);
}
