using UnityEngine;
using System.Collections.Generic;
using System;

public interface IBattleController
{
    public List<Unit> GetUnits();
    public void GenerateUnits();

    public event Action onBattleEnd;

    public void TotalEnemiesDecrease();

    public int GetTotalEnemies();

    public void CheckBattleEnd();
}
